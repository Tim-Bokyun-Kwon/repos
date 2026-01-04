using M3.API.M3P.Auth;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Store;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace M3.API.M3P
{
    public class UserCheckActionAttribute: ActionFilterAttribute
    {
        private const string USER_KEY = "userKey";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.ContainsKey(USER_KEY))
            {
                int userKey = -1;
                if (int.TryParse(context.ActionArguments[USER_KEY].ToString(), out userKey)) {

                    UserManager userManager = new UserManager();
                    DAL_EN_Users user = userManager.GetUserByKey(userKey);
                    if (user.Key == DalConst.KEY_UNDEFINED)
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

            base.OnActionExecuting(context);
        }
    }
}
