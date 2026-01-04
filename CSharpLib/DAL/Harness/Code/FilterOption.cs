using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Harness
{
  public class FilterOption
  {
    public DalField Field { get; set; }
    public FieldOperator Operator { get; set; } = FieldOperator.Equal;
    public FieldOperator OPBefore { get; set; } = FieldOperator.And;

    public static string ToString(FieldOperator aFilterOperator, string aValue)
    {
      string result = string.Empty;
      string singleValue = string.Format("'{0}'", aValue);
      switch (aFilterOperator)
      {
        case FieldOperator.None:
          result = string.Empty;
          break;
        case FieldOperator.Equal:
          result = string.Format("= {0}", singleValue);
          break;
        case FieldOperator.GraterThan:
          result = string.Format("> {0}", singleValue);
          break;
        case FieldOperator.GraterThanEqual:
          result = string.Format(">= {0}", singleValue);
          break;
        case FieldOperator.LessThan:
          result = string.Format("< {0}", singleValue);
          break;
        case FieldOperator.LessThanEqual:
          result = string.Format("<= {0}", singleValue);
          break;
        case FieldOperator.Or:
          result = "OR";
          break;
        case FieldOperator.And:
          result = "AND";
          break;
        case FieldOperator.IsNull:
          result = " IS NULL";
          break;
        case FieldOperator.NotNull:
          result = " IS NOT NULL";
          break;
        case FieldOperator.In:
          result = string.Format(" IN ({0})", aValue);
          break;
        case FieldOperator.NotIn:
          result = string.Format(" NOT IN ({0})", aValue);
          break;
      }

      return result;
    }
  }

  public class SortOption
  {
    public DalField Field { get; set; }
    public SourtOrder Order { get; set; }
  }
}
