using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace M3.Dal.Fields
{
    public class DalField_Image : DalField
    {
        private byte[] fValue;

        public DalField_Image(string aFieldName, byte[] aValue) : base(aFieldName, aValue == null ? string.Empty : aValue.ToString())
        {
            fValue = aValue;
        }

        public DalField_Image(string aFieldName) : base(aFieldName) { }

        public byte[] Value
        {
            get
            {
                return fValue;
            }
            set
            {
                fValue = value;
                ValueAsString = Convert.ToBase64String(value);
            }
        }

        public override string ValueAsString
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
                fValue = Convert.FromBase64String(fStrValue);
            }
        }

        public override DalField Clone()
        {
            return new DalField_Image(FieldName, fValue);
        }
    }
}
