using M3.Dal.Fields;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace M3.Dal.Entity
{
    public abstract class DalEntity
    {
        public Dictionary<string, DalField> Fields { get; set; }
        public string TableName { get; set; }
        private DalField_Integer fKey;
        public int Key
        {
            get
            {
                if (fKey == null)
                {
                    fKey = Fields[KeyFieldName] as DalField_Integer;
                    if (fKey.IsNull)
                    {
                        fKey.Value = DalConst.KEY_UNDEFINED;
                    }
                }
                return fKey.Value;
            }
            set
            {
                if (fKey == null)
                {
                    fKey = Fields[KeyFieldName] as DalField_Integer;
                }
                fKey.Value = value;
            }
        }
        private int fParentKey;
        public int ParentKey
        {
            get
            {
                if (fParentKey == -1 && Fields.ContainsKey(ParentFieldName))
                {
                    string flValue = Fields[ParentFieldName].ValueAsString;
                    int value;
                    if (int.TryParse(flValue, out value))
                    {
                        fParentKey = value;
                    }
                }

                return fParentKey;
            }
            set
            {
                fParentKey = value;
                if (Fields.ContainsKey(ParentFieldName))
                {
                    Fields[ParentFieldName].ValueAsString = value.ToString();
                }
            }
        }

        public bool HasFieldChanged
        {
            get
            {
                const bool CHANGED = true;
                const bool NOT_CHANGED = false;
                foreach (var field in Fields.Values)
                {
                    if (field.IsChanged)
                        return CHANGED;
                }

                return NOT_CHANGED;
            }
        }

        public string KeyFieldName { get; set; }
        public string ParentFieldName { get; set; }

        public DalEntity(string aTableName)
        {
            TableName = aTableName;
            Fields = new Dictionary<string, DalField>();
            RegisterFields();
            KeyFieldName = "PKEY";
            if (string.IsNullOrEmpty(ParentFieldName))
            {
                ParentFieldName = "MAIN_KEY";
            }
            Key = -1;
            ParentKey = -1;
        }


        protected abstract DalEntity CreateEntity();
        protected virtual void RegisterFields() { return; }

        public DalEntity Clone()
        {
            DalEntity newEntity = CreateEntity();
            foreach (KeyValuePair<string, DalField> fld in Fields)
            {
                if (newEntity.Fields.ContainsKey(fld.Key))
                {
                    newEntity.Fields[fld.Key].ValueAsString = fld.Value.ValueAsString;
                }
            }

            return newEntity;
        }

        public object ToJson()
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            result[nameof(DalEntity)] = this.TableName;

            foreach (DalField field in Fields.Values)
            {
                result[field.FieldName] = field.ValueAsString;
            }

            return JsonConvert.SerializeObject(result);
        }

        public string GetLogInfo()
        {
            string result = $"Log Info: {TableName}";
            foreach (var field in Fields)
            {
                string value = field.Value.IsNull ? "NULL" : field.Value.ValueAsString;
                result += $"\nField Name:{field.Key}, Value:{value}";
            }

            return result;
        }
    }
}
