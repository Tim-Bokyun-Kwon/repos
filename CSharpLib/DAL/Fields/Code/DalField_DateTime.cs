using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Fields
{
  public class DalField_DateTime : DalField
  {
    private DateTime fValue;

    public DalField_DateTime(string aFieldName, DateTime aValue) : base(aFieldName, aValue.ToString())
    {
      fValue = aValue;
      fStrValue = aValue.ToString();
    }

    public DalField_DateTime(string aFieldName) : base(aFieldName) { }


    public DateTime Value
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
      get => fStrValue;
      set
      {
        DateTime dValue;
        if (DateTime.TryParse(value, out dValue))
        {
          fValue = dValue;
        }
        base.ValueAsString = value;
      }
    }

    public override DalField Clone()
    {
      DalField_DateTime result = new DalField_DateTime(FieldName, fValue);

      return result;
    }
  }
}
