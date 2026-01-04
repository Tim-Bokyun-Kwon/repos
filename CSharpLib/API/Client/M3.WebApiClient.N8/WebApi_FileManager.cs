using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace M3.WebApiClient
{
    public class WebApi_FileManager
    {
        public async Task<bool> UploadFile(byte[] fileContents, string fileName, string TableName, int pkey)
        {
            try
            {
                string requestUri = $"{WebApiClient_Manager.APIServerUri}/UploadFile?storeId={WebApiClient_Manager.EncryptedStoreId}";
                using (HttpClient client = new HttpClient())
                using (var form = new MultipartFormDataContent())
                {
                    client.DefaultRequestHeaders.Add("Post", "application/json");
                    form.Add(new StringContent(fileName), "FileName");
                    form.Add(new StringContent(TableName), "TableName");
                    form.Add(new StringContent(pkey.ToString()), "PKEY");
                    ByteArrayContent fileContent = new ByteArrayContent(fileContents);
                    form.Add(fileContent, "FileContent");

                    using (HttpResponseMessage response = await client.PostAsync(requestUri, form))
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
