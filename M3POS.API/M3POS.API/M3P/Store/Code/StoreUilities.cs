using M3.Dal.Entity;
using System.Net.Http;
using System.Threading.Tasks;
using System;

namespace M3.API.M3P.Store
{
    public class StoreUilities
    {
        public string GenerateEndPointUri(DAL_EN_Store storeInfo)
        {
            if (storeInfo == null || storeInfo.Key == DalConst.KEY_UNDEFINED)
            {
                return string.Empty;
            }

            return $"http://{storeInfo.IpAddress.Value}";
        }

        public async Task<bool> IsStoreActive(DAL_EN_Store store)
        {
            try
            {
                string endPointUri = GenerateEndPointUri(store);
                Guid input = Guid.NewGuid();
                endPointUri += $"/API/ProcessRequests/HealthCheck?aMessage={input}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");

                    using (HttpResponseMessage response = await client.GetAsync(endPointUri))
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        return input.ToString() == responseBody;
                    }
                }

            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}
