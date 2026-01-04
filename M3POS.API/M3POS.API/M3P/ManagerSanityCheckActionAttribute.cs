using M3.API.M3P.Auth;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace M3.API.M3P
{
    public class ManagerSanityCheckActionAttribute : ActionFilterAttribute
    {
        private const string STORE_ID = "storeId";
        private const string USER_KEY = "userKey";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.ContainsKey(USER_KEY) && context.ActionArguments.ContainsKey(STORE_ID))
            {
                int userKey = -1;
                string userKeyDecrypted = EncryptionHelper.Decrypt(context.ActionArguments[USER_KEY].ToString());
                if (int.TryParse(userKeyDecrypted, out userKey))
                {

                    UserManager userManager = new UserManager();
                    DAL_EN_Users user = userManager.GetUserByKey(userKey);
                    if (user.Key == DalConst.KEY_UNDEFINED || user.GroupId.Value != (int)UserGroup.Manager)
                    {
                        context.HttpContext.Response.StatusCode = 401;
                        context.HttpContext.Response.Headers.Clear();

                        string logMsg = $"Invalid Request: {context.HttpContext.Request.Path}";
                        foreach (var arg in context.ActionArguments)
                        {
                            logMsg += $",{arg.Key}={arg.Value}";
                        }
                        ErrorLog.LogMessage($"{logMsg}");
                        context.Result = new JsonResult("Invalid Request");
                    }
                }
                else
                {
                    context.HttpContext.Response.StatusCode = 401;
                    context.HttpContext.Response.Headers.Clear();
                    context.Result = new JsonResult("Invalid Request");

                }
            }
            else
            {
                context.HttpContext.Response.StatusCode = 401;
                context.HttpContext.Response.Headers.Clear();
                context.Result = new JsonResult("Invalid Request");

            }

            base.OnActionExecuting(context);

        }
    }
}
