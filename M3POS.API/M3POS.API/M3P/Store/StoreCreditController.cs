using M3.API.M3P.Auth;
using M3.API.M3P.Payment;
using M3.API.Notification;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Store;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.API.M3P.Store
{
    [Route("API/[controller]")]
    [StoreCheckAction]
    [UserCheckAction]
    [ApiController]
    public class StoreCreditController : Controller
    {

        [HttpGet]
        [Route("GetStoreCreditToken")]
        public async Task<ActionResult> GetStoreCreditToken(string storeId, int userKey)
        {

            UserManager userManager = new UserManager();
            var user = userManager.GetUserByKey(userKey);
            if (user.Key == DalConst.KEY_UNDEFINED)
            {
                return BadRequest("Invalid Input");
            }

            Web_StoreCreditManager storeCreditManager = new Web_StoreCreditManager();
            var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
            var token = storeCreditManager.GenerateVerificationTokens(storeIdDescripted, userKey);
            if (token == DalConst.KEY_UNDEFINED.ToString())
            {
                return BadRequest("Unexpected error has occurred.");
            }

            return Ok(token);
        }

        [HttpGet]
        [Route("IssueCredit")]
        public async Task<ActionResult> IssueCredit(string encryptedStoreId, int userKey, double amount, string token, int orderId, string comments)
        {
            Web_StoreCreditManager storeCreditManager = new Web_StoreCreditManager();
            var isVerified = storeCreditManager.VerifyToken(token);
            if (!isVerified)
                return BadRequest("Invalid Inputs.");

            try
            {
                var storeIdDescripted = EncryptionHelper.Decrypt(encryptedStoreId);
                var storeInfo = Store_Manager.GetStore(storeIdDescripted);
                DAL_EN_Store_Credit storeCreditIssued = storeCreditManager.IssueStoreCredit(userKey, amount, storeInfo.Key, orderId, comments);
                if (storeCreditIssued.Key == DalConst.KEY_UNDEFINED)
                {
                    return BadRequest("Unexpected error occurred.");
                }

                return Ok(storeCreditIssued.Key);
            }
            catch
            {
                return BadRequest("Unexpected error occurred.");
            }
        }

        private async Task<DAL_EN_Users> RetrieveUserFromUserIdKey()
        {
            var bodyStr = "";
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8, true, 1024, true))
            {
                bodyStr = await reader.ReadToEndAsync();
            }
            Dictionary<string, string> userData = JsonConvert.DeserializeObject<Dictionary<string, string>>(bodyStr);
            string userIdKey = string.Empty;
            if (userData.TryGetValue("UserKey", out userIdKey) && !string.IsNullOrEmpty(userIdKey))
            {
                UserManager userManager = new UserManager();
                DAL_EN_Users user = userManager.GetUserByIDKey(userIdKey);
                return user;
            }

            return new DAL_EN_Users();
        }

        [HttpPost]
        [Route("GetStoreCreditTransactionDetails")]
        public async Task<ActionResult> GetStoreCreditTransactionDetails()
        {
            DAL_EN_Users user = await RetrieveUserFromUserIdKey();
            if (user.Key != DalConst.KEY_UNDEFINED)
            {
                return await GetStoreCreditTransactionDetails(string.Empty, user.Key);
            }

            return Ok();
        }

        [HttpGet]
        [Route("GetStoreCreditTransactionDetails")]
        public async Task<ActionResult> GetStoreCreditTransactionDetails(string storeId, int userKey)
        {
            UserManager userManager = new UserManager();
            var user = userManager.GetUserByKey(userKey);
            Web_StoreCreditManager creditManager = new Web_StoreCreditManager();

            var result = creditManager.GetStoreCreditUseDetails(userKey);
            List<string> jsonResult = result.ConvertAll<string>(e => $" {e.ISSUE_DATE.Value},{e.AMOUNT.Value},{e.Comments.Value}");
            //var jsonResult = JsonConvert.SerializeObject(result);

            return Ok(jsonResult);
        }

        [HttpPost]
        [Route("GetCurrentStoreCreditBalance")]
        public async Task<ActionResult> GetCurrentStoreCreditBalance()
        {
            DAL_EN_Users user = await RetrieveUserFromUserIdKey();
            if (user.Key != DalConst.KEY_UNDEFINED)
            {
                return Ok(user.STORE_CREDIT_BALANCE.Value);
            }

            return Ok(0);
        }

        [HttpGet]
        [Route("GetCurrentStoreCreditBalance")]
        public async Task<ActionResult> GetCurrentStoreCreditBalance(string storeId, int userKey)
        {
            UserManager userManager = new UserManager();
            var user = userManager.GetUserByKey(userKey);

            return Ok(user.STORE_CREDIT_BALANCE.ValueAsString);
        }



        [HttpGet]
        [Route("UpdateStoreCreditUse")]
        public async Task<ActionResult> UpdateStoreCreditUse(string storeId, int userKey, double amount, string token, int orderId)
        {
            double useAmount = amount * -1;
            return await IssueCredit(storeId, userKey, useAmount, token, orderId, string.Empty);
        }

        [HttpGet]
        [Route("GetStoreCreditRequested")]
        public async Task<ActionResult> GetStoreCreditRequested(string storeId, int userKey, int orderKey)
        {
            try
            {
                var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
                var storeInfo = Store_Manager.GetStore(storeIdDescripted);
                Web_StoreCreditManager storeCreditManager = new Web_StoreCreditManager();
                var storeCredit = storeCreditManager.GetStoreCreditRequested(storeInfo.Key, userKey, orderKey);

                return Ok(storeCredit.AMOUNT.Value);
            }
            catch (Exception ex)
            {

                return BadRequest("Unexpected error occured.");
            }
        }

    }
}
