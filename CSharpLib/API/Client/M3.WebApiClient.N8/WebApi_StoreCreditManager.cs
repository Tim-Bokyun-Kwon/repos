using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace M3.WebApiClient
{
    public class WebApi_StoreCreditManager
    {
        public async Task<string> GetStoreCreditToken(int userKey)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/StoreCredit/GetStoreCreditToken?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={userKey}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    using (HttpResponseMessage response = await client.GetAsync(requestUri))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            return responseBody;
                        }

                        return string.Empty;
                    }
                }
            }
            catch (Exception e)
            {
                return string.Empty;
            }
        }
        public async Task<int> UpdateStoreCreditUse(int userKey, double amount, string token, int orderId)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/StoreCredit/UpdateStoreCreditUse?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={userKey}&&amount={amount}&&token={token}&&orderId={orderId}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    using (HttpResponseMessage response = await client.GetAsync(requestUri))
                    {
                        int key = DalConst.KEY_UNDEFINED;
                        if (response.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            if (int.TryParse(responseBody, out key))
                            {
                                return key;
                            }
                        }
                    }
                }

                return DalConst.KEY_UNDEFINED;
            }
            catch (Exception e)
            {
                return DalConst.KEY_UNDEFINED;
            }
        }

        public async Task<bool> IssueStoreCredit(string token, int userKey, double amount, int orderId, string comments)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/StoreCredit/IssueCredit?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={userKey}&&amount={amount}&&token={token}&&orderId={orderId}&&comments={comments}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    using (HttpResponseMessage response = await client.GetAsync(requestUri))
                    {
                        return response.StatusCode == System.Net.HttpStatusCode.OK;
                    }
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<string> GetCurrentStoreCreditBalance(int userKey)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/StoreCredit/GetCurrentStoreCreditBalance?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={userKey}";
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

        public async Task<List<List<string>>> GetStoreCreditUseDetails(int userKey)
        {
            List<List<string>> reslult = new List<List<string>>();
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/StoreCredit/GetStoreCreditTransactionDetails?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={userKey}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    using (HttpResponseMessage response = await client.GetAsync(requestUri))
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        var records = JsonSerializer.Deserialize(responseBody, typeof(List<string>)) as List<string>;
                        foreach (var resultItem in records)
                        {
                            string[] map = resultItem.Split(',');
                            reslult.Add(new List<string>() { map[0], map[1], map[2] });
                        }

                        return reslult;
                    }
                }
            }
            catch (Exception e)
            {
                return reslult;
            }
        }

        private static DateTime? m_hasConnectionErrorWaitUtil;
        public double GetStoreCreditRequested(int userKey, int orderKey)
        {
            if (userKey == DalConst.KEY_UNDEFINED || orderKey == DalConst.KEY_UNDEFINED ||
                (m_hasConnectionErrorWaitUtil.HasValue && m_hasConnectionErrorWaitUtil.Value.CompareTo(DateTime.Now) > 0))
            { return 0; }

            var task = Task.Run(async () =>
            {
                try
                {
                    string requestUri = $"{WebApiClient_Manager.APIServerUri}/StoreCredit/GetStoreCreditRequested?storeId={WebApiClient_Manager.EncryptedStoreId}&&userKey={userKey}&&orderKey={orderKey}";
                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Get", "application/json");
                        using (HttpResponseMessage response = await client.GetAsync(requestUri))
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            double result = 0;
                            if (double.TryParse(responseBody, out result))
                            {
                            }
                            m_hasConnectionErrorWaitUtil = null;
                            return result;
                        }
                    }
                }
                catch (HttpRequestException httpException)
                {
                    if (httpException.HttpRequestError == HttpRequestError.ConnectionError)
                    {
                        m_hasConnectionErrorWaitUtil = DateTime.Now.AddMinutes(1);
                    }

                    return 0;
                }
                catch (Exception e)
                {
                    return 0;
                }
            });
            task.Wait();

            return task.Result;
        }
    }
}
