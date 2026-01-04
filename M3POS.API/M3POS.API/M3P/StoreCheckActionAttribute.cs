using M3.API.M3P.Auth;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Store;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace M3.API.M3P
{
    public class StoreCheckActionAttribute : ActionFilterAttribute
    {
        private const string STORE_ID = "storeId";

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.ActionArguments.ContainsKey(STORE_ID))
            {
                var storeId = context.ActionArguments[STORE_ID];
                var storeInfo = Store_Manager.GetStore(storeId.ToString());
                if (storeInfo.Key == DalConst.KEY_UNDEFINED)
                {
                    storeInfo = Store_Manager.GetStore(EncryptionHelper.Decrypt(storeId.ToString()));
                }

                if (storeInfo.Key == DalConst.KEY_UNDEFINED)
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
                    return;
                }

            }

            base.OnActionExecuting(context);
        }
    }
}
