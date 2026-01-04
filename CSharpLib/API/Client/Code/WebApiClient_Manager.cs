using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace M3.WebApiClient
{
    public class WebApiClient_Manager
    {
        private static string s_apiServerUri;
        private static string s_encryptedStoreId;

        public static string APIServerUri => s_apiServerUri;
        public static string EncryptedStoreId => s_encryptedStoreId;

        public static void RegisterApiServer(string serverUri)
        {
            s_apiServerUri = serverUri;
        }

        public static void RegisterStoreId(string storeId)
        {
            s_encryptedStoreId = storeId;
        }

        public async Task<bool> UpdateStoreIpaddress(string ipaddress)
        {
            try
            {
                string requestUri = $"{s_apiServerUri}/Store/UpdateStoreIpaddress?storeId={s_encryptedStoreId}&&storeIpaddress={ipaddress}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    await client.GetAsync(requestUri);
                }
            }
            catch (Exception e)
            {
                return false;
            }

            return true;
        }

        public async Task<string> GetStoreIpaddress()
        {
            try
            {
                string requestUri = $"{s_apiServerUri}/Store/GetStoreIpaddress?storeId={s_encryptedStoreId}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    using (HttpResponseMessage response = await client.GetAsync(requestUri))
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        return responseBody;
                    }
                }
            }
            catch (Exception e)
            {
                return string.Empty;
            }
        }
    }
}
