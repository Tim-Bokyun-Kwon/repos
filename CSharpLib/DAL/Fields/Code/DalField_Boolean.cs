using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Fields
{
  public class DalField_Boolean : DalField
  {
    private bool fValue;

    public DalField_Boolean(string aFieldName, bool aValue) : base(aFieldName, aValue.ToString())
    {
      fValue = aValue;
    }

    public DalField_Boolean(string aFieldName) : base(aFieldName) { }


    public bool Value
    {
      get
      {
        return fValue;
      }
      set
      {
        fValue = value;
        ValueAsString = value.ToString();
        //IsChanged = ValueAsString != value.ToString();
      }
    }

    public override string ValueAsString
    {
      get => base.ValueAsString;
      set
      {
        bool bValue;
        if (bool.TryParse(value, out bValue))
        {
          fValue = bValue;
        }

        base.ValueAsString = value;
      }
    }

    public override DalField Clone()
    {
      DalField_Boolean field = new DalField_Boolean(FieldName, fValue);

      return field;
    }
  }
}
