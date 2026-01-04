using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Fields
{
    public abstract class DalField
    {
        protected string fStrValue = string.Empty;
        public bool IsInit { get; set; }
        public bool IsChanged
        {
            get { return OldValue != fStrValue; }
        }
        public string FieldName { get; set; }
        public bool IsVisible = false;

        public string ParentTableName { get; set; }
        public int ParentThemeId { get; set; }
        public string ParentValueColumn { get; set; }
        public string OldValue { get; set; }
        public object ExtendedObject { get; set; }

        public DalField(string aFieldName, string aValue)
        {
            OldValue = fStrValue;
            fStrValue = aValue;
            FieldName = aFieldName;
        }
        public DalField(string aFieldName)
        {
            FieldName = aFieldName;
        }

        public virtual string ValueAsString
        {
            get => fStrValue;
            set
            {
                if (IsInit)
                {
                    OldValue = value;
                    IsInit = false;
                }
                else
                {
                    OldValue = fStrValue;
                }
                fStrValue = value;
            }
        }

        public abstract DalField Clone();

        public bool IsNull { get { return string.IsNullOrEmpty(fStrValue); } }
    }
}
