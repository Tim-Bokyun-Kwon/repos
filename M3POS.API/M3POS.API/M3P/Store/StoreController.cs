using M3.API.M3P.Auth;
using M3.Dal.Entity;
using M3.Store;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using System.Web;

namespace M3.API.M3P.Store
{
    [Route("API/[controller]")]
    [ApiController]
    public class StoreController : Controller
    {

        [HttpGet]
        [Route("UpdateStoreIpaddress")]
        public async Task<ActionResult> UpdateStoreIpaddress(string storeId, string storeIpaddress)
        {
            try
            {
                var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
                var storeInfo = Store_Manager.GetStore(storeIdDescripted);
                if (storeInfo.Key == DalConst.KEY_UNDEFINED)
                {
                    return BadRequest("Store does not exist");
                }
                storeInfo.IpAddress.Value = storeIpaddress;
                Store_Manager.UpdateStore(storeInfo);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest("Unexpeted error has occurred");
            }
        }


        [HttpGet]
        [Route("GetStoreIpaddress")]
        public async Task<ActionResult> GetStoreIpaddress(string storeId)
        {
            try
            {
                var newId = HttpUtility.UrlDecode(storeId);
                var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
                var storeInfo = Store_Manager.GetStore(storeIdDescripted);
                if (storeInfo.Key == DalConst.KEY_UNDEFINED)
                {
                    return BadRequest("Store does not exist");
                }

                return Ok(storeInfo.IpAddress.ValueAsString.Replace(":8733", ""));
            }
            catch (Exception e)
            {
                return BadRequest("Unexpeted error has occurred");
            }
        }


        [HttpGet]
        [Route("GetStoreKey")]
        public async Task<ActionResult> GetStoreKey(string storeId)
        {
            try
            {
                var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
                var storeInfo = Store_Manager.GetStore(storeIdDescripted);
                if (storeInfo.Key == DalConst.KEY_UNDEFINED)
                {
                    return BadRequest("Store does not exist");
                }

                return Ok(storeInfo.PKEY.ValueAsString);
            }
            catch (Exception e)
            {
                return BadRequest("Unexpeted error has occurred");
            }
        }
    }
}
