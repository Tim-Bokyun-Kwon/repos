using M3.API.M3P.Auth;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Store;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace M3.API.M3P.Services
{
    [Route("API/[controller]")]
    [ApiController]
    public class DalEntityController : ControllerBase
    {
        const string ID_Store_Field = "ID_Store";

        private DalEntity ReadEntity(string tableName, int key, int storeId)
        {
            if (storeId == DalConst.KEY_UNDEFINED)
                return null;

            using (DalHarness harness = new DalHarness())
            {
                DalEntity entityFound = harness.CreateEntityByTableName(tableName);
                if (entityFound == null)
                    return entityFound;

                entityFound.Key = key;

                if (entityFound.Fields.ContainsKey(ID_Store_Field))
                {
                    FilterOption store = new FilterOption { Field = entityFound.Fields[ID_Store_Field] };
                    store.Field.ValueAsString = storeId.ToString();

                    harness.Read(entityFound, new List<FilterOption>() { store });

                    return entityFound;
                }

                harness.Read(entityFound);

                return entityFound;
            }
        }


        [HttpGet]
        [Route("GetEntity")]
        public ActionResult GetEntity(string tableName, int key, string storeId)
        {
            try
            {
                var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
                var storeInfo = Store_Manager.GetStore(storeIdDescripted);
                if (storeInfo.Key == DalConst.KEY_UNDEFINED)
                    return BadRequest("Store Id is not identified");

                DalEntity entityFound = ReadEntity(tableName, key, storeInfo.Key);

                if (entityFound == null || entityFound.Key == DalConst.KEY_UNDEFINED)
                    return BadRequest("Invalid input data");

                return Ok(entityFound.ToJson());
            }
            catch (Exception e)
            {
                return BadRequest("Unexpected Error has occurred");
            }
        }

        /// <summary>
        /// Update if entity exists, otherwise, insert
        /// </summary>
        /// <param name="tableData">table data in JSON format</param>
        /// <param name="storeId">store id</param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateEntity")]
        public async Task<ActionResult> UpdateEntity(string storeId)
        {
            var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
            var storeInfo = Store_Manager.GetStore(storeIdDescripted);
            if (storeInfo.Key == DalConst.KEY_UNDEFINED)
                return BadRequest("Store Id is not identified");

            var tableData = "";
            using (StreamReader reader = new StreamReader(Request.Body, Encoding.UTF8, true, 1024, true))
            {
                tableData = await reader.ReadToEndAsync();
            }

            var result = JsonSerializer.Deserialize(tableData, typeof(Dictionary<string, string>)) as Dictionary<string, string>;
            if (!result.ContainsKey(nameof(DalEntity)) || !result.ContainsKey("PKEY"))
                return BadRequest("Invalid tableData");

            int key = DalConst.KEY_UNDEFINED;
            if (!int.TryParse(result["PKEY"], out key))
                return BadRequest("Invalid tableData");

            string tableName = result[nameof(DalEntity)];
            DalEntity entityFound = ReadEntity(tableName, key, storeInfo.Key);
            if (entityFound == null || entityFound.Key == DalConst.KEY_UNDEFINED)
            {
                //insert
                DalEntity newEntity = DalHarnessExtension.EntityFromJson(tableData);
                if (newEntity != null)
                {
                    if (newEntity.Fields.ContainsKey(ID_Store_Field))
                    {
                        newEntity.Fields[ID_Store_Field].ValueAsString = storeInfo.Key.ToString();
                    }

                    using (DalHarness harness = new DalHarness())
                    {
                        harness.Insert(newEntity);
                    }
                }
            }
            else
            {
                //update
                entityFound.UpdateEntity(tableData);
            }

            return Ok();
        }


        [HttpDelete]
        [Route("DeleteEntity")]
        public ActionResult DeleteEntity(string storeId, string tableName, int key)
        {
            var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
            var storeInfo = Store_Manager.GetStore(storeIdDescripted);
            if (storeInfo.Key == DalConst.KEY_UNDEFINED)
                return BadRequest("Store Id is not identified");

            DalEntity entityFound = ReadEntity(tableName, key, storeInfo.Key);
            if (entityFound.Key == DalConst.KEY_UNDEFINED)
            {
                return BadRequest("Invalid input data.");
            }

            entityFound.Delete();

            return Ok();
        }
    }
}
