using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Fields
{
	public class DalField_Float : DalField
	{
		private double fValue;

		public DalField_Float(string aFieldName, double aValue) : base(aFieldName, aValue.ToString())
		{
			fValue = aValue;
			fStrValue = aValue.ToString();
		}

		public DalField_Float(string aFieldName) : base(aFieldName) { }

		public double Value
		{
			get
			{
				return fValue;
			}
			set
			{
				fValue = value;
				ValueAsString = value.ToString();
				//IsChanged = true;
			}
		}

		public override string ValueAsString
		{
			get => base.ValueAsString;
			set
			{
				double dValue;
				if (double.TryParse(value, out dValue))
				{
					fValue = dValue;
				}
				base.ValueAsString = value;
			}
		}

    public override DalField Clone()
    {
			return new DalField_Float(FieldName, fValue);

		}
  }
}
