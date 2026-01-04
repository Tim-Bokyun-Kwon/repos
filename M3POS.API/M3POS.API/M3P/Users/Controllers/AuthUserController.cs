//using M3.API.M3P.JWT;
//using M3.Email;
//using M3.Email.Verification;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System;

//namespace M3.API.M3P.Users.Controllers
//{
//    [Route("API/[controller]")]
//    [ApiController]
//    public class AuthUserController : Controller
//    {
//        private AuthenicationHelper m_authHelper;
//        private AuthenicationHelper AuthHelper
//        {
//            get
//            {
//                if (m_authHelper == null)
//                {
//                    m_authHelper = new AuthenicationHelper();
//                }

//                return m_authHelper;
//            }
//        }

//        [HttpPost]
//        [Route("Login")]
//        [AllowAnonymous]
//        public ActionResult Login(string userName, string password)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
//                    return Unauthorized("Invalid User input");

//                UserInfo userInfo = null;
//                if (AuthHelper.LogIn(userName, password, out userInfo))
//                {
//                    userInfo.Token = JWTCore.GenerateJWTToken(new UserAuthInfo() { Name = userName, PW = password, Role = Policies.Admin });
//                    object result = new
//                    {
//                        token = userInfo.Token,
//                        userInfo
//                    };

//                    return Ok(result);
//                }

//                return Unauthorized("Invalid User inputs");
//            }
//            catch (Exception ex)
//            {
//                return Unauthorized("Unexpected error occured");
//            }
//        }

//        [HttpGet]
//        [Route("Account/Confirm")]
//        public ActionResult Account(string key)
//        {
//            UserInfo userInfo = null;
//            if (AuthHelper.IsTokenValid(key, out userInfo) && AuthHelper.VerifiedEmail(userInfo))
//            {
//                return Ok("Confirmed");
//            }

//            return BadRequest("Invalid key or key expired");
//        }

//        [HttpPost]
//        [Route("CreateAccount")]
//        public ActionResult CreateAccount(string userName, string password)
//        {
//            try
//            {
//                if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
//                    return BadRequest("Invalid User input");

//                UserInfo userInfo = null;
//                if (AuthHelper.CreateAccount(userName, password, out userInfo))
//                {
//                    object result = new { Token = userInfo.Token };

//                    //send verification email
//                    string host = Request.Host.Value;
//                    VerificationEmailInfo emailInfo = new VerificationEmailInfo();
//                    emailInfo.ConfirmationLink = string.Format("{2}://{0}/API/AuthUser/Account/Confirm?key={1}", host, userInfo.Token, Request.Scheme);
//                    emailInfo.To.Add(userName);
//                    emailInfo.IsBodyHtml = true;
//                    emailInfo.ValidTime = userInfo.LastUpdatedTime.AddMinutes(UserInfo.ValidTime_Mins);

//                    SendEmail email = new SendEmail(emailInfo);
//                    email.Send();

//                    return new JsonResult(result);
//                }

//                return BadRequest(string.Format("{0} is already existing in our system.", userName));
//            }
//            catch (Exception ex)
//            {
//                return BadRequest("Unexpected error occured");
//            }
//        }

//        [HttpGet]
//        [Route("GetData")]
//        public ActionResult GetData()
//        {
//            return Ok("Ok getdata");
//        }
//    }
//}
