using M3.API.M3P.Auth;
using M3.API.M3P.Payment;
using M3.API.M3P.Store;
using M3.API.Notification;
using M3.CreditCardTerminal;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.StoreCredit;
using M3.Rendering.Ordering;
using M3.Store;
using M3.WCF.ProcessOnlineRequests;
using M3.WebPayment;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace M3.API.Payment
{
    [Route("API/[controller]")]
    [ApiController]
    public class PaymentController : Controller
    {

        private double CalculateAmountWithTax(WebPaymentProfile profile)
        {
            double tax = 0;
            double subTotal = CalculateAmount(profile, out tax);
            tax = Math.Round(tax, 2, MidpointRounding.ToEven);

            return Math.Round(subTotal + tax, 2, MidpointRounding.ToEven);
        }

        private double CalculateAmount(WebPaymentProfile profile, out double tax)
        {
            double total = 0;
            tax = 0;
            try
            {
                foreach (var paymentInfo in profile.PaymentProfile)
                {
                    using (DalHarness harness = new DalHarness())
                    {
                        DAL_EN_Menu menu = harness.Read(new DAL_EN_Menu() { Key = paymentInfo.menuKey }) as DAL_EN_Menu;
                        if (menu == null || !menu.IsActive.Value || menu.IsSoldOut.Value)
                            throw new InvalidOperationException("Invalid menu. Either menu is inactive or sold out");

                        double itemAmoutn = menu.PRICE.Value * paymentInfo.count;
                        if (!StoreCreditManager.IsStoreCreditCategory(menu.ID_CAT.Value) && paymentInfo.optionsSelected?.Length > 0)
                        {
                            Dictionary<int, DalEntity> optionLookup = harness.ReadEntities(new DAL_EN_Sub_Menu() { ParentKey = paymentInfo.menuKey }).ToDictionary();
                            foreach (int optionKey in paymentInfo.optionsSelected)
                            {
                                DalEntity entitySubMenu = null;
                                if (optionLookup.TryGetValue(optionKey, out entitySubMenu))
                                {
                                    DAL_EN_Sub_Menu subMenu = entitySubMenu as DAL_EN_Sub_Menu;

                                    if (subMenu == null || !subMenu.IsActive.Value || subMenu.IsSoldOut.Value)
                                        throw new InvalidOperationException("Invalid Sub Menu. Either Sub Menu is inactive or sold out");

                                    itemAmoutn += subMenu.PRICE.Value * paymentInfo.count;
                                }
                            }
                        }
                        total += itemAmoutn;

                        if (!StoreCreditManager.IsStoreCreditCategory(menu.ID_CAT.Value))
                        {
                            tax += itemAmoutn * WebPaymentCore.TaxRate;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("Invalid menu information.");
            }

            return Math.Round(total, 2, MidpointRounding.ToEven);
        }

        private bool IsContactBlackList(string contact)
        {

            Store_Manager storeManager = new Store_Manager();
            DAL_EN_BlackList blackList = storeManager.FindBlackList(contact);

            return blackList != null;
        }

        private bool IsWithinStoreHours(string storeId)
        {
            if (DalHarness.OPERATION_MODE != OperationMode.Production)
                return true;

            Store_Manager storeManager = new Store_Manager();
            DAL_EN_StoreHours storeHour = storeManager.GetWorkHoursByDayOfWeek(DateTime.Now.DayOfWeek, storeId);
            if (storeHour == null)
                return false;

            DateTime currentTime = DateTime.Now;
            DateTime openTime = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day, storeHour.OpenTime.Value.Hour, storeHour.OpenTime.Value.Minute, 0);
            DateTime closeTime = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day, storeHour.CloseTime.Value.Hour, storeHour.CloseTime.Value.Minute, 0);

            var holidays = storeManager.GetStoreHolidays(storeId);
            DateTime today = new DateTime(currentTime.Year, currentTime.Month, currentTime.Day);

            return currentTime.CompareTo(openTime) >= 0 && currentTime.CompareTo(closeTime) <= 0 && !holidays.Any(holiday => holiday.DATE.Value.CompareTo(today) == 0);
        }

        private bool IsProfileValid(WebPaymentProfile profile, SquarePaymentInfo info)
        {
            double grandTotal = 0;
            try
            {
                grandTotal = CalculateAmountWithTax(profile);
            }
            catch (Exception e)
            {
                ErrorLog.LogMessage(e.ToString());
                return false;
            }

            double amountCharged = Math.Round(profile.Amount, 2, MidpointRounding.ToEven);

            return profile != null && profile.LocationId == info.LocationId && amountCharged == grandTotal;
        }


        private PaymentInfo GeneratePaymentInfo(WebPaymentProfile paymentInfo)
        {
            PaymentInfo info = new PaymentInfo();
            double tax = 0;
            info.Amount = CalculateAmount(paymentInfo, out tax);
            info.Tax = Math.Round(tax, 2, MidpointRounding.ToEven);
            info.Tips = paymentInfo.Tips;
            info.requestedStoreCreditAmount = paymentInfo.requestedStoreCreditAmount * -1;

            return info;
        }

        private OrderDetailInfo[] GenerateOrderDetails(WebPaymentProfile paymentInfo)
        {
            List<OrderDetailInfo> orders = new List<OrderDetailInfo>();

            foreach (WebPaymentInfo payInfo in paymentInfo.PaymentProfile)
            {
                OrderDetailInfo info = new OrderDetailInfo() { MenuKey = payInfo.menuKey, Count = payInfo.count, SubMenuKeys = payInfo.optionsSelected };
                orders.Add(info);
            }

            return orders.ToArray();
        }

        private OnlineOrderInfo GetOnlineOrderInfo(WebPaymentProfile paymentProfile)
        {
            OnlineOrderInfo info = new OnlineOrderInfo();
            info.PayInfo = GeneratePaymentInfo(paymentProfile);
            info.OrderDetails = GenerateOrderDetails(paymentProfile);
            info.Date = DateTime.Now;
            Random ran = new Random(DateTime.Now.Millisecond);
            info.DeliveryID = ran.Next(1, 999999).ToString("D6");
            info.Order_Status = paymentProfile.IsPayAtStore ? Ref_Order_Status.NotPaid : Ref_Order_Status.FinishPayment;
            if (info.PayInfo.Total == 0)
            {
                info.Order_Status = Ref_Order_Status.FinishPayment;
            }

            return info;
        }

        private async Task<OnlineOrderInfo> PlaceOrder(WebPaymentProfile paymentInfo, DAL_EN_Store store)
        {
            OnlineOrderInfo info = GetOnlineOrderInfo(paymentInfo);
            UserManager userManager = new UserManager();

            var userInfo = userManager.GetUserByIDKey(paymentInfo.UserKey);
            if (userInfo.Key != DalConst.KEY_UNDEFINED)
            {
                info.UserKey = userInfo.Key;
            }
            try
            {
                StoreUilities storeUilities = new StoreUilities();
                string endPointUri = storeUilities.GenerateEndPointUri(store);
                endPointUri += $"/API/ProcessRequests/ProcessOnlineOrder";
                using (HttpClient client = new HttpClient())
                {
                    string bodyStr = JsonConvert.SerializeObject(info);
                    StringContent queryString = new StringContent(bodyStr);

                    //Issue store credit use
                    Web_StoreCreditManager storeCreditManager = new Web_StoreCreditManager();
                    DAL_EN_Store_Credit store_Credit = new DAL_EN_Store_Credit();
                    if (paymentInfo.requestedStoreCreditAmount > 0)
                    {
                        double useCredit = paymentInfo.requestedStoreCreditAmount * -1;
                        store_Credit = storeCreditManager.IssueStoreCredit(userInfo.Key, useCredit, store.Key, DalConst.KEY_UNDEFINED, string.Empty);
                        if (store_Credit.Key == DalConst.KEY_UNDEFINED)
                        {
                            info.DeliveryID = DalConst.KEY_UNDEFINED.ToString();
                            return info;
                        }
                    }

                    using (HttpResponseMessage response = await client.PostAsync(endPointUri, queryString))
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        int orderKey = DalConst.KEY_UNDEFINED;
                        if (response.StatusCode == System.Net.HttpStatusCode.OK &&
                            int.TryParse(responseBody, out orderKey) &&
                            orderKey != DalConst.KEY_UNDEFINED)
                        {
                            store_Credit.ID_OrderDetails.Value = orderKey;
                            storeCreditManager.UpdateStoreCreditEntity(store_Credit);
                            info.OrderKey = orderKey;

                            return info;
                        }

                        info.DeliveryID = DalConst.KEY_UNDEFINED.ToString();
                        return info;
                    }
                }
            }
            catch (Exception e)
            {
                info.DeliveryID = DalConst.KEY_UNDEFINED.ToString();
                return info;
            }
        }

        private string GenerateOrderCompleteMessage(string orderReference)
        {
            string issueMessage = $"Thanks for your order\n\nyour order has been placed successfuly.\n\nOrder reference number is {orderReference}.";
            issueMessage += $"\nPlease provide the order reference number when you pick up your order!";

            return issueMessage;
        }

        private void SendOrderCompleteNotification(DAL_EN_Users user, string orderReference)
        {
            M3.API.Notification.Notification notification = new M3.API.Notification.Notification();
            NotificationInfo info = new NotificationInfo();
            info.Message = GenerateOrderCompleteMessage(orderReference);
            info.Contact = user.CONTACT.Value;
            info.EmailAddress = user.EMAIL.Value;
            info.NotificationType = Notification.Notification.NotificationType.Either;
            if (DalHarness.OPERATION_MODE != OperationMode.Production)
            {
                info.EmailAddress = M3.SystemSettings.POSSettings.AdminEmail;
                info.NotificationType = Notification.Notification.NotificationType.Both;
            }
            notification.SendNotification(info);
        }

        [HttpPost]
        [Route("ProcessPayment")]
        public async Task<ActionResult> ProcessPayment()
        {
            try
            {
                var bodyStr = "";
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8, true, 1024, true))
                {
                    bodyStr = await reader.ReadToEndAsync();
                }
                RecordOnlineOrderRequest(bodyStr);

                WebPaymentProfile paymentInfo = JsonConvert.DeserializeObject<WebPaymentProfile>(bodyStr);
                paymentInfo.StoreId = EncryptionHelper.Decrypt(paymentInfo.StoreId);


                string validationMsg = await ValidatePaymentInfo(paymentInfo);
                if (!string.IsNullOrEmpty(validationMsg))
                    return BadRequest(validationMsg);

                WebPaymentCore payment = new WebPaymentCore();
                var storeEntity = Store_Manager.GetStore(paymentInfo.StoreId);
                var squareInfo = WebPaymentManager.GetPaymentInfo(storeEntity.Key);
                TerminalPaymentInfo result = await payment.PaymentAsync(paymentInfo, squareInfo);

                OnlineOrderInfo orderInfo = null;
                if (result.Status == WebPaymentCore.PaymentStatus_Complete)
                {
                    //place an order
                    DAL_EN_Users user = new DAL_EN_Users();
                    try
                    {
                        user = UpdateUserInfo(paymentInfo);
                        paymentInfo.UserKey = EncryptionHelper.Encrypt(user.Key.ToString());
                        orderInfo = await PlaceOrder(paymentInfo, storeEntity);
                        if (orderInfo.DeliveryID == DalConst.KEY_UNDEFINED.ToString())
                        {
                            //refund
                            //TerminalPaymentInfo refundResult = await payment.RefundAsync(result.PaymentId, squareInfo);
                            return BadRequest("API:Store closed or POS has an issue");
                        }

                        Web_StoreCreditManager storeCreditManager = new Web_StoreCreditManager();
                        bool storeCreditTransactionResult = storeCreditManager.ProcessStoreCreditPurchase(orderInfo, paymentInfo, storeEntity.Key);
                        if (!storeCreditTransactionResult)
                        {
                            return BadRequest($"API:System has encounter unexpected error during funding store credit. Please contact {M3.SystemSettings.POSSettings.CompanyName}.");
                        }
                    }
                    catch (Exception e)
                    {
                        //refund
                        return BadRequest("API:Store closed or POS has an issue");
                    }

                    SendOrderCompleteNotification(user, orderInfo?.DeliveryID);
                }

                return Ok(new { order = orderInfo?.DeliveryID });
            }
            catch (Exception ex)
            {
                return BadRequest("API:Invalid User input");
            }
        }

        private void RecordOnlineOrderRequest(string requestBody)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_OnlineOrderRequestRecords recordRequest = new DAL_EN_OnlineOrderRequestRecords();
                recordRequest.Requests.Value = requestBody;
                recordRequest.DATE.Value = DateTime.Now;

                harness.Insert(recordRequest);
            }
        }

        [HttpPost]
        [Route("ProcessPaymentAtStore")]
        public async Task<ActionResult> ProcessPaymentAtStore()
        {
            try
            {
                var bodyStr = "";
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8, true, 1024, true))
                {
                    bodyStr = await reader.ReadToEndAsync();
                }
                RecordOnlineOrderRequest(bodyStr);

                WebPaymentProfile paymentInfo = JsonConvert.DeserializeObject<WebPaymentProfile>(bodyStr);
                paymentInfo.IsPayAtStore = true;
                paymentInfo.StoreId = EncryptionHelper.Decrypt(paymentInfo.StoreId);

                string validationMsg = await ValidatePaymentInfo(paymentInfo);
                if (!string.IsNullOrEmpty(validationMsg))
                {
                    return BadRequest(validationMsg);
                }

                if (IsContactBlackList(paymentInfo.Contact))
                {
                    return BadRequest($"API:The Contact number({paymentInfo.Contact}) cannot place an order at store. Based on our records, the contact number has no show records. Please pay online. or Please contact Loobapbap.");
                }

                OnlineOrderInfo orderInfo = null;
                //place an order
                DAL_EN_Users user = new DAL_EN_Users();
                try
                {
                    var storeEntity = Store_Manager.GetStore(paymentInfo.StoreId);
                    user = UpdateUserInfo(paymentInfo);
                    paymentInfo.UserKey = EncryptionHelper.Encrypt(user.Key.ToString());
                    orderInfo = await PlaceOrder(paymentInfo, storeEntity);
                    if (orderInfo.DeliveryID == DalConst.KEY_UNDEFINED.ToString())
                    {
                        //refund
                        return BadRequest("API:Store closed or POS has an issue");
                    }
                }
                catch (Exception e)
                {
                    //refund
                    return BadRequest("API:Store closed or POS has an issue");
                }

                SendOrderCompleteNotification(user, orderInfo?.DeliveryID);

                return Ok(new { order = orderInfo?.DeliveryID });
            }
            catch (Exception ex)
            {
                return BadRequest("API:Invalid User input");
            }
        }

        private async Task<string> ValidatePaymentInfo(WebPaymentProfile paymentInfo)
        {
            var storeEntity = Store_Manager.GetStore(paymentInfo.StoreId);
            if (storeEntity.Key == DalConst.KEY_UNDEFINED)
                return "API:Invalid User data";

            if (!IsWithinStoreHours(paymentInfo.StoreId))
                return "API:Out of store hours, Please try again later or Contact the store.";

            var squareInfo = WebPaymentManager.GetPaymentInfo(storeEntity.Key);
            if (!IsProfileValid(paymentInfo, squareInfo))
                return "API:Invalid User input";

            //check if store POS is active
            StoreUilities storeUilities = new StoreUilities();
            bool isStoreActive = await storeUilities.IsStoreActive(storeEntity);
            if (!isStoreActive)
                return "API:Store closed or POS has an issue, Please try again later or Contact the LooBapBap.";

            if (paymentInfo.IsPayAtStore)
            {
                var userManager = new UserManager();
                var found = userManager.FindVerification(paymentInfo.Contact);
                if (found.Count == 0)
                {
                    return "API:Contact number is not verified.";
                }
            }

            //Check if store credit use is requested but there must be no credit store purchase.
            //requted store credit use must not be over the payment total and no more than current balance
            string message = string.Empty;
            if (!IsRequestedStoreCrediUseValid(paymentInfo, out message))
            {
                return message;
            }

            return string.Empty;
        }

        /// <summary>
        /// Check if store credit use is requested but there must be no credit store purchase.
        /// Requested store credit use must not be over the payment total and no more than current balance
        /// </summary>
        private bool IsRequestedStoreCrediUseValid(WebPaymentProfile paymentInfo, out string message)
        {
            message = string.Empty;
            if (paymentInfo.requestedStoreCreditAmount > 0)
            {
                var userManager = new UserManager();

                var found = userManager.FindVerification(paymentInfo.Contact);
                if (found.Count == 0)
                {
                    message = "API:Contact number is not verified.";
                    return false;
                }
                var userFound = userManager.GetActiveUserByContact(paymentInfo.Contact);
                if (userFound.Key == DalConst.KEY_UNDEFINED)
                {
                    //user entity must be exist to use store credit.
                    message = $"API:Invalid contact number. Please contact {M3.SystemSettings.POSSettings.CompanyName}.";
                    return false;
                }

                double balance = userFound.STORE_CREDIT_BALANCE.Value;
                if (paymentInfo.requestedStoreCreditAmount > balance)
                {
                    message = $"API:Not enough store crecit balance.";
                    return false;
                }

                double totalWithTax = CalculateAmountWithTax(paymentInfo);
                if (paymentInfo.requestedStoreCreditAmount > totalWithTax)
                {
                    message = $"API:Requested store credit use cannot be more than total amount.";
                    return false;
                }

                if (paymentInfo.PaymentProfile.Any(p => StoreCreditManager.IsStoreCreditCategory(p.catId)))
                {
                    message = $"API:Store Credit Cannot be used for purchasing Store Credit.";
                    return false;
                }

            }

            //no store credit use requested
            return true;
        }

        private DAL_EN_Users UpdateUserInfo(WebPaymentProfile paymentInfo)
        {
            UserManager userManager = new UserManager();
            DAL_EN_Users userFound = userManager.GetUserByIDKey(paymentInfo.UserKey);
            if (userFound.Key == DalConst.KEY_UNDEFINED)
            {
                //user is not singed in or no account
                var user = userManager.GetActiveUserByContact(paymentInfo.Contact);
                if (user.Key == DalConst.KEY_UNDEFINED)
                {
                    //Creating user with contact and name
                    userFound.CONTACT.Value = paymentInfo.Contact;
                    userFound.FNAME.Value = paymentInfo.FName;
                    userFound.LNAME.Value = paymentInfo.LName;
                    userManager.InsertUser(userFound);
                    return userFound;
                }
                else
                {
                    userFound = user;
                }
            }

            if (userFound.Key != DalConst.KEY_UNDEFINED)
            {
                if (!string.IsNullOrEmpty(paymentInfo.FName) && string.IsNullOrEmpty(userFound.FNAME.Value))
                {
                    userFound.FNAME.Value = paymentInfo.FName;
                }

                if (!string.IsNullOrEmpty(paymentInfo.LName) && string.IsNullOrEmpty(userFound.LNAME.Value))
                {
                    userFound.LNAME.Value = paymentInfo.LName;
                }

                if (string.IsNullOrEmpty(userFound.CONTACT.Value))
                {
                    userFound.CONTACT.Value = paymentInfo.Contact;
                }

                userManager.UpdateUser(userFound);
            }

            return userFound;
        }
    }
}
