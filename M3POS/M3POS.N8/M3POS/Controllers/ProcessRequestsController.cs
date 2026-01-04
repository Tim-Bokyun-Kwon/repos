using M3.API.M3P.Payment;
using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Devlivery.WebOnline;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using M3.WCF.ProcessOnlineRequests;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace M3.POS.Controllers
{
    [Route("API/[controller]")]
    [ApiController]
    public class ProcessRequestsController : Controller
    {
        [HttpGet]
        [Route("HealthCheck")]
        public async Task<ActionResult> HealthCheck(string aMessage)
        {
            if (!Delivery_WebOnline.OnlineOrderServiceActive)
                return BadRequest("Online order is not activated.");

            return Ok(aMessage);
        }

        [HttpGet]
        [Route("SetOnlineOrderState")]
        public async Task<ActionResult> SetOnlineOrderState(bool activate)
        {
            Delivery_WebOnline.OnlineOrderServiceActive = activate;

            return Ok();
        }

        [HttpGet]
        [Route("GetOnlineOrderState")]
        public async Task<ActionResult> GetOnlineOrderState()
        {
            return Ok(Delivery_WebOnline.OnlineOrderServiceActive);
        }


        [HttpPost]
        [Route("ProcessOnlineOrder")]
        public async Task<ActionResult> ProcessOnlineOrder()
        {
            if (!Delivery_WebOnline.OnlineOrderServiceActive)
                return BadRequest("Online order is not activated.");

            try
            {
                var bodyStr = "";
                using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8, true, 1024, true))
                {
                    bodyStr = await reader.ReadToEndAsync();
                }

                OnlineOrderInfo anOrderInfo = JsonConvert.DeserializeObject<OnlineOrderInfo>(bodyStr);

                int result = DalConst.KEY_UNDEFINED;
                int userKey = Helper_Users.CreateOrUpdateUsersFromAPI(anOrderInfo.UserKey);

                anOrderInfo.UserKey = userKey;
                Application.Current.Dispatcher.Invoke(() =>
                {
                    BLP_ProcessRequestedOrder blp = new BLP_ProcessRequestedOrder();

                    result = blp.ProcessOrder(anOrderInfo);
                    var main = System.Windows.Application.Current.MainWindow;
                    Dashboard dsh = new Dashboard(main);
                    dsh.CurrentOrderType = Ref_Order_Type.Online;
                    main.Content = dsh.Render();
                });

                return Ok(result);
            }
            catch (Exception e)
            {
                return BadRequest("Unexpeted error has occurred");
            }
        }


        private PaymentInfo GeneratePaymentInfo(WebPaymentProfile paymentInfo)
        {
            PaymentInfo info = new PaymentInfo();

            info.Amount = CalculateAmount(paymentInfo);
            info.Tax = Math.Round(info.Amount * Processor_Transaction_Fees.TaxRate, 2, MidpointRounding.ToEven);
            info.Tips = paymentInfo.Tips;

            return info;
        }
        private double CalculateAmount(WebPaymentProfile profile)
        {
            double total = 0;
            try
            {
                foreach (var paymentInfo in profile.PaymentProfile)
                {
                    using (DalHarness harness = new DalHarness())
                    {
                        DAL_EN_Menu menu = harness.Read(new DAL_EN_Menu() { Key = paymentInfo.menuKey }) as DAL_EN_Menu;
                        if (menu == null || !menu.IsActive.Value || menu.IsSoldOut.Value)
                            throw new InvalidOperationException("Invalid menu. Either menu is inactive or sold out");

                        total += menu.PRICE.Value * paymentInfo.count;
                        if (paymentInfo.optionsSelected?.Length > 0)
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

                                    total += subMenu.PRICE.Value * paymentInfo.count;
                                }
                            }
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

            return info;
        }
    }
}
