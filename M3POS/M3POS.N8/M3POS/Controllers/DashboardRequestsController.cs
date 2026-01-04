using CefSharp.DevTools.DOMSnapshot;
using M3.API.M3P.Auth;
using M3.Dal.App;
using M3.Rendering.Ordering;
using M3.WebApiClient;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.POS.Controllers
{
    [Route("API/[controller]")]
    [ApiController]
    public class DashboardRequestsController : Controller
    {
        [HttpGet]
        [Route("GetDashboardInfo")]
        public async Task<ActionResult> GetDashboardInfo(string targetDate, string dateOption)
        {
            string[] parsedDate = targetDate.Split(' ');
            string newDate = string.Join(' ', parsedDate.Skip(1).Take(4));

            DateTime requestedDate = DateTime.Now;
            if (!DateTime.TryParseExact(newDate, "MMM d yyyy HH:mm:ss", new CultureInfo("en-US"), DateTimeStyles.None, out requestedDate))
                return BadRequest();

            if(dateOption == BLP_SalesSummary.OPTION_DAILY)
            {
                requestedDate = new DateTime(requestedDate.Year, requestedDate.Month, requestedDate.Day);
            }
            else
            {
                requestedDate = new DateTime(requestedDate.Year, requestedDate.Month, 1);
            }

            BLP_SalesSummary salesSummary = new BLP_SalesSummary(requestedDate, string.Empty, dateOption, 0, 0, false);
            var salesResult = salesSummary.GenerateSalesSummary();
            salesResult.AllItems.Clear();
            salesResult.OrdersForSaveFile.Clear();
            salesResult.PaymentsLookup.Clear();
            salesResult.TransactionsLookup.Clear();
            var result = JsonConvert.SerializeObject(salesResult, Formatting.Indented);

            return Ok(result);
        }
    }
}
