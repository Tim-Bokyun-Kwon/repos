using M3.API.M3P.Auth;
using M3.API.M3P.Store;
using M3.API.Notification;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Email;
using M3.Email.Verification;
using M3.Store;
using M3.TextService;
using M3.Users;
using M3.WCF.ProcessOnlineRequests;
using M3.WebPayment;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.API.M3P.Auth
{
    [Route("API/[controller]")]
    [StoreCheckAction]
    [ApiController]
    public class AuthController : Controller
    {

        [HttpGet]
        [Route("GetStoreToken")]
        public ActionResult GetStoreToken(string storeId)
        {
            string descypted = EncryptionHelper.Decrypt(storeId);
            var storeInfo = Store_Manager.GetStore(descypted);
            if (storeInfo.Key != DalConst.KEY_UNDEFINED)
            {
                var squareStoreInfo = WebPaymentManager.GetPaymentInfo(storeInfo.Key);

                return Json(new { locationId = squareStoreInfo.LocationId, appId = squareStoreInfo.ApplicationId, opMode = DalHarness.OPERATION_MODE, taxRate = WebPaymentCore.TaxRate });
            }

            return BadRequest("The store has not been identified");
        }


        [HttpGet]
        [Route("CreateUserByContact")]
        public ActionResult CreateUserByContact(string storeId, string contact)
        {
            try
            {
                var userManager = new UserManager();
                var newUser = userManager.CreateUserByContact(contact);

                return Ok(newUser.ToJson());
            }
            catch
            {
                return BadRequest(new { message = $"Unexpected error occurred. Please try again later." });
            }

        }


        [HttpGet]
        [Route("ChangePassword")]
        public ActionResult ChangePassword(string userId, string password)
        {
            try
            {
                var userManager = new UserManager();
                var pwValidationMsg = userManager.ValidatePassword(password);
                if (!string.IsNullOrEmpty(pwValidationMsg))
                    return BadRequest(pwValidationMsg);


                var userFound = userManager.GetUserById(userId);
                if (userFound.Key != DalConst.KEY_UNDEFINED)
                {
                    userManager.ChangePassword(userFound, password);

                    //send varification email
                    PasswordResetEmailInfo verificationEmailInfo = new PasswordResetEmailInfo();
                    verificationEmailInfo.To.Add(userId);
                    Guid token = Guid.NewGuid();
                    userFound.Token.Value = token.ToString();
                    userFound.TokenExpiryDate.Value = DateTime.Now.AddDays(7);
                    verificationEmailInfo.ValidTime = userFound.TokenExpiryDate.Value;
                    userManager.UpdateUser(userFound);
                    verificationEmailInfo.IsBodyHtml = true;
                    string domainUri = DalHarness.OPERATION_MODE == OperationMode.Production ? "https://www.loobapbap.ca:8884" : "http://localhost:5001";
                    string targetUri = domainUri + $"/API/Auth/ConfirmChangePassword?token={token}";
                    verificationEmailInfo.ConfirmationLink = targetUri;

                    SendEmail email = new SendEmail(verificationEmailInfo);
                    email.Send();

                    return Ok(new { message = "A Confirmation email has been sent. please check the email and confirm the password." });
                }
                else
                {
                    return BadRequest(new { message = $"Invalid inputs. Please check the email address and password." });
                }
            }
            catch
            {
                return BadRequest(new { message = $"Unexpected error occurred. Please try again later." });
            }
        }

        [HttpGet]
        [Route("CreateUser")]
        public ActionResult CreateUser(string userId, string password)
        {
            try
            {
                var userManager = new UserManager();
                var pwValidationMsg = userManager.ValidatePassword(password);
                if (!string.IsNullOrEmpty(pwValidationMsg))
                    return BadRequest(pwValidationMsg);


                var userFound = userManager.GetUserById(userId);
                if (userFound.Key == DalConst.KEY_UNDEFINED || !userFound.IsActive.Value)
                {
                    //create user
                    if (userFound.Key == DalConst.KEY_UNDEFINED)
                        userFound = userManager.CreateUser(userId, password);

                    //send varification email
                    VerificationEmailInfo verificationEmailInfo = new VerificationEmailInfo();
                    verificationEmailInfo.To.Add(userId);
                    Guid token = Guid.NewGuid();
                    userFound.Token.Value = token.ToString();
                    userFound.TokenExpiryDate.Value = DateTime.Now.AddDays(7);
                    verificationEmailInfo.ValidTime = userFound.TokenExpiryDate.Value;
                    userManager.UpdateUser(userFound);
                    verificationEmailInfo.IsBodyHtml = true;
                    string domainUri = DalHarness.OPERATION_MODE == OperationMode.Production ? "https://www.loobapbap.ca:8884" : "http://localhost:5001";
                    string targetUri = domainUri + $"/API/Auth/ActivateAccount?token={token}";
                    verificationEmailInfo.ConfirmationLink = targetUri;

                    SendEmail email = new SendEmail(verificationEmailInfo);
                    email.Send();

                    return Ok(new { message = "An activation email has been sent. please check the email and activate the account." });
                }
                else
                {
                    return BadRequest(new { message = $"The user id({userId}) is already existing in our system." });
                }
            }
            catch
            {
                return BadRequest(new { message = $"Unexpected error occurred. Please try again later." });
            }
        }


        [HttpGet]
        [Route("ManagerSignIn")]
        public ActionResult ManagerSignIn(string userId, string password)
        {
            var userManager = new UserManager();
            var userFound = userManager.GetUserById(userId);
            if (userFound.GroupId.Value != (int)UserGroup.Manager)
            {
                return BadRequest($"Current user does not have an access.");
            }

            return SignIn(userId, password);
        }

        [HttpGet]
        [Route("SignIn")]
        public ActionResult SignIn(string userId, string password)
        {
            var userManager = new UserManager();

            var userFound = userManager.GetUserById(userId);
            var pwEncripted = EncryptionHelper.Encrypt(password);
            bool isPwMatched = userFound.PW.Value == pwEncripted;
            if (userFound.Key == DalConst.KEY_UNDEFINED || !userFound.IsActive.Value || !isPwMatched)
            {
                return BadRequest($"Either user Id or password is not correct.");
            }

            var userKey = EncryptionHelper.Encrypt(userFound.Key.ToString());
            bool isVerified = false;
            if (!string.IsNullOrEmpty(userFound.CONTACT.Value))
            {
                var verificationsFound = userManager.FindVerification(userFound.CONTACT.Value);
                if (verificationsFound.Count > 0 && verificationsFound.FirstOrDefault() is DAL_EN_Verifications verification)
                {
                    isVerified = verification.IsVerified.Value &&
                        (verification.User_Id.Value == DalConst.KEY_UNDEFINED || verification.User_Id.Value == userFound.Key);
                    if (verification.User_Id.Value == DalConst.KEY_UNDEFINED)
                    {
                        using (DalHarness harness = new DalHarness())
                        {
                            verification.User_Id.Value = userFound.Key;
                            harness.Update(verification);
                        }
                    }
                }
            }

            return Ok(new { UserIDKey = userKey, contact = userFound.CONTACT.Value, fName = userFound.FNAME.Value, lName = userFound.LNAME.Value, isVerified = isVerified });
        }

        [HttpGet]
        [Route("ConfirmChangePassword")]
        public ActionResult ConfirmChangePassword(string token)
        {
            var userManager = new UserManager();
            var userFound = userManager.GetUserByToken(token);
            if (userFound.Key != DalConst.KEY_UNDEFINED)
            {
                if (userFound.TokenExpiryDate.Value.CompareTo(DateTime.Now) >= 0)
                {
                    userFound.IsActive.Value = true;
                    userManager.UpdateUser(userFound);
                }
                else
                {
                    return BadRequest($"The link has already expired.");
                }
            }

            return Ok("New password has been confirmed successfully.");
        }

        [HttpGet]
        [Route("ActivateAccount")]
        public ActionResult ActivateAccount(string token)
        {
            var userManager = new UserManager();
            var userFound = userManager.GetUserByToken(token);
            if (userFound.Key != DalConst.KEY_UNDEFINED)
            {
                if (userFound.TokenExpiryDate.Value.CompareTo(DateTime.Now) >= 0)
                {
                    userFound.IsActive.Value = true;
                    userManager.UpdateUser(userFound);
                }
                else
                {
                    return BadRequest($"The link has already expired.");
                }
            }

            return Ok("Your account has been activated successfully.");
        }


        private string ExtractNumbers(string contactNumber)
        {
            if (string.IsNullOrEmpty(contactNumber))
                return string.Empty;

            string result = string.Empty;
            for (int idx = 0; idx < contactNumber.Length; idx++)
            {
                var c = contactNumber[idx];
                if (char.IsDigit(c))
                    result += c;
            }

            return result;
        }

        private bool IsContactBlackList(string contact)
        {

            Store_Manager storeManager = new Store_Manager();
            DAL_EN_BlackList blackList = storeManager.FindBlackList(contact);

            return blackList != null;
        }

        [HttpGet]
        [Route("CanSendCode")]
        public ActionResult CanSendCode(string contactNumber)
        {
            if (IsContactBlackList(contactNumber))
            {
                return BadRequest($"The Contact number({contactNumber}) cannot place an order at store.");
            }

            return Ok();
        }

        [HttpGet]
        [Route("SendCode")]
        public ActionResult SendCode(string storeId, string contactNumber, string userKey, bool editRequested = false)
        {
            if (IsContactBlackList(contactNumber))
            {
                return BadRequest(new { message = $"The Contact number({contactNumber}) cannot place an order at store. Based on our records, the contact number has no show records. Please pay online. or Please contact Loobapbap." });
            }

            contactNumber = ExtractNumbers(contactNumber);
            try
            {
                UserManager userManager = new UserManager();
                int key = DalConst.KEY_UNDEFINED;
                string keyDecrypted = string.Empty;
                try
                {
                    keyDecrypted = EncryptionHelper.Decrypt(userKey);
                }
                catch
                {
                }

                DAL_EN_Users userFound = new DAL_EN_Users();
                if (userKey != DalConst.KEY_UNDEFINED.ToString() && int.TryParse(keyDecrypted, out key))
                {
                    userFound = userManager.GetUserByKey(key);
                    if (editRequested && userFound.Key != DalConst.KEY_UNDEFINED && !string.IsNullOrEmpty(userFound.CONTACT.Value) && userFound.CONTACT.Value != contactNumber)
                    {
                        //user requested to change the contact number.
                        //need removed old contact number.
                        var oldVerifications = userManager.FindVerification(userFound.CONTACT.Value);

                        using (DalHarness harness = new DalHarness())
                        {
                            foreach (var oldVerification in oldVerifications)
                            {
                                harness.Delete(oldVerification);
                            }

                            userFound.CONTACT.Value = string.Empty;
                            harness.Update(userFound);
                        }
                    }
                }
                var verifications = userManager.FindVerification(contactNumber);

                var userVerification = verifications.Where(v => v is DAL_EN_Verifications verif && verif.User_Id.Value != DalConst.KEY_UNDEFINED).FirstOrDefault() as DAL_EN_Verifications;
                if (userFound.Key != DalConst.KEY_UNDEFINED && userVerification != null && userVerification.IsVerified.Value)
                {
                    if (string.IsNullOrEmpty(userFound.CONTACT.Value) && userVerification.User_Id.Value == userFound.Key)
                    {
                        userFound.CONTACT.Value = contactNumber;
                        userManager.UpdateUser(userFound);
                    }

                    //this covers the scenario that user tries to set phone number that is already being unsed by someone else.
                    if (userVerification.User_Id.Value != userFound.Key)
                    {
                        return BadRequest(new { message = $"Invalid contact number." });
                    }

                    return Ok(new { verificationToken = Guid.NewGuid(), isVerified = true });
                }

                //the contact number is not in our system. create verification code and send
                using (DalHarness harness = new DalHarness())
                {
                    Random ran = new Random(DateTime.Now.Millisecond);
                    string verificationCode = ran.Next(1, 999999).ToString("D6");

                    DAL_EN_Verifications verification = new DAL_EN_Verifications();
                    if (verifications.Count == 0)
                    {
                        //no one is used this contact number
                        verification.User_Id.Value = userFound.Key;
                        verification.Contact.Value = contactNumber;
                        verification.VerificationCode.Value = verificationCode;
                        verification.IsVerified.Value = false;
                        harness.Insert(verification);
                    }
                    else
                    {
                        //this contact number might have been verified without signin
                        verification = verifications.FirstOrDefault() as DAL_EN_Verifications;
                        verification.User_Id.Value = userFound.Key;
                        verification.VerificationCode.Value = verificationCode;
                        verification.IsVerified.Value = false;
                        harness.Update(verification);
                    }


                    string message = string.Format("Hello, This is LooBapBap\nThe verification code is {0}.", verificationCode);
                    try
                    {
                        bool isValid = SMS.Vaildate(contactNumber);
                        if (!isValid)
                        {
                            return BadRequest(new { message = $"The contact number is invalid." });
                        }

                        if (DalHarness.OPERATION_MODE == OperationMode.Production)
                        {
                            SMS.SendSMS(message, contactNumber);
                        }
                        else
                        {
                            M3.API.Notification.Notification notification = new M3.API.Notification.Notification();
                            NotificationInfo info = new NotificationInfo();
                            info.Message = message;
                            info.Contact = userFound.CONTACT.Value;
                            info.NotificationType = Notification.Notification.NotificationType.SMS;
                            if (DalHarness.OPERATION_MODE != OperationMode.Production)
                            {
                                info.EmailAddress = M3.SystemSettings.POSSettings.AdminEmail;
                                info.NotificationType = Notification.Notification.NotificationType.Both;
                            }
                            notification.SendNotification(info);
                        }
                    }
                    catch
                    {
                        harness.Delete(verification);
                        return BadRequest(new { message = $"Please make sure that the contact number is correct." });
                    }

                    return Ok(new { verificationToken = Guid.NewGuid() });
                }
            }
            catch (Exception e)
            {
                return BadRequest(new { message = $"Unexpected error occurred." });
            }
        }


        [HttpGet]
        [Route("VerifyCode")]
        public ActionResult VerifyCode(string storeId, string contactNumber, string verificationCode, string userKey)
        {
            try
            {
                int userId = DalConst.KEY_UNDEFINED;
                UserManager userManager = new UserManager();
                DAL_EN_Users user = userManager.GetUserByIDKey(userKey);
                if (user.Key != DalConst.KEY_UNDEFINED)
                {
                    //user is singed in
                    userId = user.Key;
                }
                var verifications = userManager.FindVerification(contactNumber);

                var userVerification = verifications.Where(v => v is DAL_EN_Verifications verif && verif.User_Id.Value == userId).FirstOrDefault() as DAL_EN_Verifications;
                if (userVerification == null)
                {
                    return BadRequest(new { message = $"Invalid data." });
                }

                if (userVerification.VerificationCode.Value == verificationCode)
                {
                    userVerification.IsVerified.Value = true;
                    userManager.UpdateVerification(userVerification);
                    if (user.Key != DalConst.KEY_UNDEFINED && (string.IsNullOrEmpty(user.CONTACT.Value) || user.CONTACT.Value != contactNumber))
                    {
                        user.CONTACT.Value = contactNumber;

                        userManager.UpdateUser(user);
                        Web_StoreCreditManager storeCreditManager = new Web_StoreCreditManager();
                        storeCreditManager.MigrateStoreCreditByCleanoutUserInfo(user);
                    }


                    return Ok();
                }

                return BadRequest(new { message = $"Please make sure that the verification code is correct." });
            }
            catch (Exception e)
            {
                return BadRequest(new { message = $"Unexpected error occurred." });
            }
        }

        [HttpGet]
        [Route("GetUserInfo")]
        public ActionResult GetUserInfo(string storeId, int userKey)
        {
            UserManager userManager = new UserManager();
            DAL_EN_Users user = userManager.GetUserByKey(userKey);
            if (user.Key == DalConst.KEY_UNDEFINED)
            {
                return BadRequest(new { message = "User not found" });
            }

            return Ok(user.ToJson());
        }


        [HttpGet]
        [Route("GetUserInfoByContact")]
        public ActionResult GetUserInfoByContact(string storeId, string contact)
        {
            if (string.IsNullOrEmpty(contact))
                return BadRequest("Invalid contact.");

            DAL_EN_Users userFound = new DAL_EN_Users();
            UserManager userManager = new UserManager();
            userFound = userManager.GetActiveUserByContact(contact);

            if (userFound == null || userFound.Key == DalConst.KEY_UNDEFINED)
            {
                return BadRequest(new { message = "User not found" });
            }

            return Ok(userFound.ToJson());
        }

        [HttpPost]
        [Route("UpdateUserName")]
        public async Task<ActionResult> UpdateUserName()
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
                if (user.Key != DalConst.KEY_UNDEFINED)
                {
                    user.FNAME.Value = userData["fName"];
                    user.LNAME.Value = userData["lName"];
                    userManager.UpdateUser(user);
                }

                return Ok();
            }

            return BadRequest();
        }
    }
}
