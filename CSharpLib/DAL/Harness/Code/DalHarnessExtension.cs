using M3.Dal.Entity;
using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace M3.Dal.Harness
{
    public static class DalHarnessExtension
    {
        public static Dictionary<int, DalEntity> ToDictionary(this List<DalEntity> source)
        {
            Dictionary<int, DalEntity> result = new Dictionary<int, DalEntity>();
            foreach (DalEntity dalEntity in source)
            {
                result[dalEntity.Key] = dalEntity;
            }

            return result;
        }

        public static DalEntity EntityFromJson(string tableData)
        {
            var deserializedData = JsonSerializer.Deserialize(tableData, typeof(Dictionary<string, string>)) as Dictionary<string, string>;
            if (!deserializedData.ContainsKey(nameof(DalEntity)))
                return null;

            DalEntity result = null;
            using (DalHarness harness = new DalHarness())
            {
                result = harness.CreateEntityByTableName(deserializedData[nameof(DalEntity)]);
                foreach (var nv in deserializedData)
                {
                    if (nv.Key == nameof(DalEntity))
                    {
                        continue;
                    }
                    else if(nv.Key == "PKEY")
                    {
                        DalField field = new DalField_Integer(nv.Key) { ValueAsString = nv.Value };
                        result.Fields[nv.Key] = field;
                        result.Key = Convert.ToInt32(nv.Value);
                    }
                    else
                    {
                        DalField field = new DalField_String(nv.Key) { ValueAsString = nv.Value };
                        result.Fields[nv.Key] = field;
                    }
                }

                return result;
            }
        }

        public static void UpdateEntity(this DalEntity entity, string tableData)
        {
            var result = JsonSerializer.Deserialize(tableData, typeof(Dictionary<string, string>)) as Dictionary<string, string>;
            if (!result.ContainsKey(nameof(DalEntity)) || !result.ContainsKey("PKEY"))
                return;

            using (DalHarness harness = new DalHarness())
            {
                foreach (var nv in result)
                {
                    if (nv.Key == nameof(DalEntity))
                        continue;

                    entity.Fields[nv.Key].ValueAsString = nv.Value;
                }

                harness.Update(entity);
            }
        }

        public static void Delete(this DalEntity entity)
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Delete(entity);
            }
        }
    }
}
