using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Entity
{
  public enum Ref_Restriction_Type
  {
    None = 0,
    CashOnly = 1,
    CashWithMinAmount = 2,
    MinAmount = 3,
    Employee = 4,
    DayOfWeek = 5,
    MinWorkHours = 6
  }

  public static class RestrictionType
  {
    private static Dictionary<string, Ref_Restriction_Type> fRestrictions;

    static RestrictionType()
    {
      fRestrictions = new Dictionary<string, Ref_Restriction_Type>();

      foreach (int value in Enum.GetValues(typeof(Ref_Restriction_Type)))
      {
        Ref_Restriction_Type restriction = (Ref_Restriction_Type)value;
        string key = GetRestrictionName(restriction);
        if (!string.IsNullOrEmpty(key))
        {
          fRestrictions[key] = restriction;
        }
      }
    }

    public static string GetRestrictionName(Ref_Restriction_Type aRestrictionType)
    {
      switch (aRestrictionType)
      {
        case Ref_Restriction_Type.CashOnly:
          return "Cash Only";
        case Ref_Restriction_Type.CashWithMinAmount:
          return "Cash with Min Amount";
        case Ref_Restriction_Type.Employee:
          return "Employee";
        case Ref_Restriction_Type.MinAmount:
          return "Min Amount";
        case Ref_Restriction_Type.DayOfWeek:
          return "Day of Week";
        case Ref_Restriction_Type.MinWorkHours:
          return "Min Work Hours";
        case Ref_Restriction_Type.None:
          return "None";
      }

      return string.Empty;
    }

    public static Ref_Restriction_Type GetType(string aValue)
    {
      if (fRestrictions.ContainsKey(aValue))
      {
        return fRestrictions[aValue];
      }

      return Ref_Restriction_Type.None;
    }
  }
}
