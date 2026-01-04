using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace M3.Dal.Fields
{
	public class DalField_Image : DalField
	{
		private Stream fValue;

		public DalField_Image(string aFieldName, Stream aValue) : base(aFieldName, aValue == null ? string.Empty : aValue.ToString())
		{
			fValue = aValue;
		}

		public DalField_Image(string aFieldName) : base(aFieldName) { }

		public Stream Value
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

    public override DalField Clone()
    {
			return new DalField_Image(FieldName, fValue);
    }
  }
}
