using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Fields
{
  public class DalField_Integer : DalField
  {
    private int fValue;

    public DalField_Integer(string aFieldName, int aValue) : base(aFieldName, aValue.ToString())
    {
      fValue = aValue;
      fStrValue = aValue.ToString();
    }
    public DalField_Integer(string aFieldName) : base(aFieldName) { }

    public int Value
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
        int iValue;
        if (int.TryParse(value, out iValue))
        {
          fValue = iValue;
        }
        base.ValueAsString = value;
      }
    }

    public override DalField Clone()
    {
      return new DalField_Integer(FieldName, fValue);
    }
  }
}
