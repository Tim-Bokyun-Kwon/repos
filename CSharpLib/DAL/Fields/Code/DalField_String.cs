using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Fields
{
	public class DalField_String : DalField
	{
		public DalField_String(string aFieldName, string aValue) : base(aFieldName, aValue)
		{
		}

		public DalField_String(string aFieldName) : base(aFieldName) { }


		public string Value
		{
			get
			{
				return fStrValue;
			}
			set
			{
				ValueAsString = value.ToString();
				fStrValue = value;
				//IsChanged = true;
			}
		}

    public override DalField Clone()
    {
			return new DalField_String(FieldName, fStrValue);
    }
  }
}
