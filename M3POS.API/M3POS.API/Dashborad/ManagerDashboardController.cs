using M3.API.M3P;
using M3.API.M3P.Auth;
using M3.API.M3P.Store;
using M3.API.M3P.Users;
using M3.Dal.Entity;
using M3.Rendering.Ordering;
using M3.Store;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace M3.API.Dashborad
{
    [Route("API/[controller]")]
    [ManagerSanityCheckAction]
    [ApiController]
    public class ManagerDashboardController : Controller
    {
        [HttpGet]
        [Route("GetSalesInfo")]
        public async Task<ActionResult> GetSalesInfo(string storeId, string userKey, string targetDate, string dateOption)
        {
            var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
            var storeEntity = Store_Manager.GetStore(storeIdDescripted);
            StoreUilities storeUilities = new StoreUilities();
            string endPointUri = storeUilities.GenerateEndPointUri(storeEntity);
            endPointUri += $"/API/DashboardRequests/GetDashboardInfo";

            endPointUri += $"?targetDate={targetDate}&dateOption={dateOption}";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    using (HttpResponseMessage response = await client.GetAsync(endPointUri))
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            return Ok(responseBody);
                        }
                    }
                }
            }
            catch (HttpIOException ex)
            {
                ex.ToString();
            }

            return BadRequest(new { message = $"Unexpected error occurred. Please try again later." });
        }

        [HttpGet]
        [Route("ActivateOnlineOrder")]
        public async Task<ActionResult> ActivateOnlineOrder(string storeId, string userKey, bool activate)
        {
            var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
            var storeEntity = Store_Manager.GetStore(storeIdDescripted);
            StoreUilities storeUilities = new StoreUilities();
            string endPointUri = storeUilities.GenerateEndPointUri(storeEntity);
            endPointUri += $"/API/ProcessRequests/SetOnlineOrderState?activate={activate}";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    using (HttpResponseMessage response = await client.GetAsync(endPointUri))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            return Ok();
                        }
                    }
                }
            }
            catch (HttpIOException ex)
            {
                ex.ToString();
            }

            return BadRequest(new { message = $"Unexpected error occurred. Please try again later." });
        }

        [HttpGet]
        [Route("GetOnlineOrderState")]
        public async Task<ActionResult> GetOnlineOrderState(string storeId, string userKey)
        {
            var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
            var storeEntity = Store_Manager.GetStore(storeIdDescripted);
            StoreUilities storeUilities = new StoreUilities();
            string endPointUri = storeUilities.GenerateEndPointUri(storeEntity);
            endPointUri += $"/API/ProcessRequests/GetOnlineOrderState";
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    using (HttpResponseMessage response = await client.GetAsync(endPointUri))
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            return Ok(responseBody);
                        }
                    }
                }
            }
            catch (HttpIOException ex)
            {
                ex.ToString();
            }

            return BadRequest(new { message = $"Unexpected error occurred. Please try again later." });
        }
    }
}
