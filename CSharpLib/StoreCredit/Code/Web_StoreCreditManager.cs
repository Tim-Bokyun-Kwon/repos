using M3.API.M3P.Auth;
using M3.API.M3P.Payment;
using M3.API.Notification;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.StoreCredit;
using M3.Store;
using M3.WCF.ProcessOnlineRequests;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;

namespace M3.API.M3P.Store
{
    public class Web_StoreCreditManager
    {
        public string GenerateVerificationTokens(string storeId, int userKey)
        {
            var storeInfo = Store_Manager.GetStore(storeId);

            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_VerificationTokens token = new DAL_EN_VerificationTokens();
                    token.Theme_ID.Value = new DAL_EN_Store_Credit().TableName;
                    token.ID_USER.Value = userKey;
                    token.ID_Store.Value = storeInfo.Key;
                    token.Token.Value = Guid.NewGuid().ToString();
                    token.EXPIRY_DATE.Value = DateTime.Now.AddHours(1);
                    token.IsConsumed.Value = false;

                    harness.Insert(token);
                    if (token.Key == DalConst.KEY_UNDEFINED)
                        return DalConst.KEY_UNDEFINED.ToString();

                    return token.Token.Value;
                }
            }
            catch
            {
                return DalConst.KEY_UNDEFINED.ToString();
            }
        }

        public bool VerifyToken(string token)
        {

            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_VerificationTokens tokenEntity = new DAL_EN_VerificationTokens();
                FilterOption filterOption = new FilterOption() { Field = tokenEntity.Token.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                filterOption.Field.ValueAsString = token;

                harness.Read(tokenEntity, new System.Collections.Generic.List<FilterOption> { filterOption });

                if (tokenEntity.Key != DalConst.KEY_UNDEFINED)
                {
                    tokenEntity.IsConsumed.Value = true;
                    harness.Update(tokenEntity);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Issue store Credit
        /// if amount > 0, meaning is to fund store credit. if amount < 0,  meaning is to use store credit.
        /// </summary>
        /// <param name="userKey"></param>
        /// <param name="amount"></param>
        /// <returns></returns>
        public DAL_EN_Store_Credit IssueStoreCredit(int userKey, double amount, int storeId, int orderKey, string comments)
        {
            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_Store_Credit credit = new DAL_EN_Store_Credit();
                    credit.ID_USER.Value = userKey;
                    credit.AMOUNT.Value = amount;
                    credit.ISSUE_DATE.Value = DateTime.Now;
                    credit.ID_Store.Value = storeId;
                    credit.ID_OrderDetails.Value = orderKey;
                    credit.Comments.Value = comments;

                    harness.Insert(credit);

                    UserManager userManager = new UserManager();
                    var user = userManager.GetUserByKey(userKey);
                    user.STORE_CREDIT_BALANCE.Value = Math.Round(user.STORE_CREDIT_BALANCE.Value + amount, 2, MidpointRounding.ToEven);
                    userManager.UpdateUser(user);
                    SendNotification(amount, user);

                    return credit;
                }
            }
            catch
            {
                return new DAL_EN_Store_Credit();
            }
        }


        private void SendNotification(double amount, DAL_EN_Users user)
        {
            M3.API.Notification.Notification notification = new M3.API.Notification.Notification();
            NotificationInfo info = new NotificationInfo();
            info.Message = GenerateStoreCreditIssueMessage(amount, user.STORE_CREDIT_BALANCE.Value);
            info.Contact = user.CONTACT.Value;
            info.NotificationType = Notification.Notification.NotificationType.SMS;
            if (DalHarness.OPERATION_MODE != OperationMode.Production)
            {
                info.EmailAddress = M3.SystemSettings.POSSettings.AdminEmail;
                info.NotificationType = Notification.Notification.NotificationType.Both;
            }
            notification.SendNotification(info);
        }


        private string GenerateStoreCreditIssueMessage(double amount, double balance)
        {
            string issueMessage = "Hi\n\n";
            if (amount < 0)
            {
                double realAmout = amount * -1;
                issueMessage += $"You have used ${realAmout} from {M3.SystemSettings.POSSettings.CompanyName} Store Credit.";
            }
            else
            {
                issueMessage += $"${amount} has been funded into {M3.SystemSettings.POSSettings.CompanyName} Store Credit.";
            }

            issueMessage += "\n";
            issueMessage += $"Your current balance is ${balance}.\n\n";
            issueMessage += $"Thank you.";

            return issueMessage;
        }

        public List<DAL_EN_Store_Credit> GetStoreCreditUseDetails(int userKey)
        {
            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_Store_Credit credit = new DAL_EN_Store_Credit();
                    FilterOption userOption = new FilterOption() { Field = credit.ID_USER.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                    userOption.Field.ValueAsString = userKey.ToString();

                    FilterOption issueOption = new FilterOption() { Field = credit.ISSUE_DATE.Clone(), Operator = FieldOperator.GraterThanEqual, OPBefore = FieldOperator.And };
                    issueOption.Field.ValueAsString = DateTime.Now.AddMonths(-1).ToString();

                    SortOption sortOption = new SortOption() { Field = credit.ISSUE_DATE.Clone(), Order = SourtOrder.Desc };

                    var result = harness.ReadEntities(credit, new List<FilterOption> { userOption, issueOption }, sortOption);
                    return result.ConvertAll<DAL_EN_Store_Credit>(e => e as DAL_EN_Store_Credit);
                }
            }
            catch
            {
                return new List<DAL_EN_Store_Credit>();
            }
        }

        public bool IsStoreCreditMenu(int menuKey, DAL_EN_Store store)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Menu menu = new DAL_EN_Menu() { Key = menuKey };

                List<FilterOption> filters = new List<FilterOption>();
                FilterOption isActive = new FilterOption() { Field = menu.IsActive.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                isActive.Field.ValueAsString = "true";
                filters.Add(isActive);

                FilterOption storeFilter = new FilterOption() { Field = menu.ID_Store.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                storeFilter.Field.ValueAsString = store.Key.ToString();
                filters.Add(storeFilter);

                harness.Read(menu, filters);

                return menu.Key != DalConst.KEY_UNDEFINED && StoreCreditManager.IsStoreCreditCategory(menu.ID_CAT.Value);
            }
        }

        public bool ProcessStoreCreditPurchase(OnlineOrderInfo orderInfo, WebPaymentProfile paymentInfo, int storeId)
        {
            try
            {
                var storeCreditPurchases = paymentInfo.PaymentProfile.Where(p => StoreCreditManager.IsStoreCreditCategory(p.catId));
                if (storeCreditPurchases.IsNullOrEmpty())
                    return true;

                using (DalHarness harness = new DalHarness())
                {
                    foreach (var purchase in storeCreditPurchases)
                    {
                        DAL_EN_Menu storeCreditMenu = new DAL_EN_Menu() { Key = purchase.menuKey };
                        harness.Read(storeCreditMenu);

                        if (storeCreditMenu.Key != DalConst.KEY_UNDEFINED && purchase.optionsSelected?.Length > 0)
                        {
                            int optionKey = purchase.optionsSelected.First();
                            DAL_EN_Sub_Menu creditOption = new DAL_EN_Sub_Menu() { Key = optionKey };
                            harness.Read(creditOption);
                            if (creditOption.Key != DalConst.KEY_UNDEFINED)
                            {
                                double price = storeCreditMenu.PRICE.Value * purchase.count;
                                double extra = price * creditOption.PRICE.Value / 100;

                                double total = Math.Round(price + extra, 2, MidpointRounding.ToEven);
                                var storeCredit = IssueStoreCredit(orderInfo.UserKey, total, storeId, orderInfo.OrderKey, string.Empty);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        public void UpdateStoreCreditEntity(DAL_EN_Store_Credit storeCredit)
        {
            if (storeCredit == null || storeCredit.Key == DalConst.KEY_UNDEFINED)
                return;

            using (DalHarness harness = new DalHarness())
            {
                harness.Update(storeCredit);
            }
        }

        public DAL_EN_Store_Credit GetStoreCreditRequested(int storeKey, int userKey, int orderKey)
        {

            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Store_Credit credit = new DAL_EN_Store_Credit();
                FilterOption userOption = new FilterOption() { Field = credit.ID_USER.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                userOption.Field.ValueAsString = userKey.ToString();

                FilterOption orderOption = new FilterOption() { Field = credit.ID_OrderDetails.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                orderOption.Field.ValueAsString = orderKey.ToString();

                FilterOption filterOption = new FilterOption() { Field = credit.ID_Store.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                filterOption.Field.ValueAsString = storeKey.ToString();

                harness.Read(credit, new List<FilterOption>() { userOption, orderOption, filterOption });

                return credit;
            }
        }


        public void MigrateStoreCreditByCleanoutUserInfo(DAL_EN_Users verfifiedUser)
        {
            UserManager userManager = new UserManager();
            var users = userManager.GetUsersByContact(verfifiedUser.CONTACT.Value);
            Web_StoreCreditManager storeCreditManager = new Web_StoreCreditManager();
            foreach (var userEntity in users)
            {
                var user = userEntity as DAL_EN_Users;
                if (user.Key != verfifiedUser.Key)
                {
                    verfifiedUser.STORE_CREDIT_BALANCE.Value += user.STORE_CREDIT_BALANCE.Value;
                    var storeCredits = GetStoreCreditUseDetails(user.Key);
                    foreach (var credit in storeCredits)
                    {
                        credit.ID_USER.Value = verfifiedUser.Key;
                        UpdateStoreCreditEntity(credit);
                    }

                    userManager.DeleteUser(user);
                }
            }

            userManager.UpdateUser(verfifiedUser);
        }
    }
}
