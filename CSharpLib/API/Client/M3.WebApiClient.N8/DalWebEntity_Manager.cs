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
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/DalEntity/GetEntity?tableName={tableName}&&key={key}&&storeId={WebApiClient_Manager.EncryptedStoreId}";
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

        public async Task<bool> UpdateEntity(string tableData)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/DalEntity/UpdateEntity?storeId={WebApiClient_Manager.EncryptedStoreId}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Post", "application/json");
                    HttpContent content = new StringContent(tableData);
                    using (HttpResponseMessage response = await client.PostAsync(requestUri, content))
                    {
                        return response.IsSuccessStatusCode;
                    }
                }
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<bool> DeleteEntity(string tableName, int key)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/DalEntity/DeleteEntity?storeId={WebApiClient_Manager.EncryptedStoreId}&tableName={tableName}&key={key}";
                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Delete", "application/json");
                    using (HttpResponseMessage response = await client.DeleteAsync(requestUri))
                    {
                        return response.IsSuccessStatusCode;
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
