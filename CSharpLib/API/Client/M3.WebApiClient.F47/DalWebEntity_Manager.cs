using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace M3.WebApiClient
{
    public class DalWebEntity_Manager
    {
        public const string ID_Store_Field = "ID_Store";
        public async Task<string> GetEntity(string tableName, int key)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/DalEntity/GetEntity?tableName={tableName}&&key={key}&&storeId={WebApiClient_Manager.StoreId}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Get", "application/json");
                    using (HttpResponseMessage response = await client.GetAsync(requestUri))
                    {
                        if (response.IsSuccessStatusCode)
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

        public async Task UpdateEntity(string tableData)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/DalEntity/UpdateEntity?storeId={WebApiClient_Manager.StoreId}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Post", "application/json");
                    HttpContent content = new StringContent(tableData);
                    await client.PostAsync(requestUri, content);
                }
            }
            catch (Exception e)
            {
            }
        }
    }
}
