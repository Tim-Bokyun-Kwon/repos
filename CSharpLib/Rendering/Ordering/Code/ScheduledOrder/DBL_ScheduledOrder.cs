using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Data;

namespace M3.Ordering.ScheduledOrder
{
  public class DBL_ScheduledOrder
  {
    public int GetMaxScheduleOrderID(DateTime aDate)
    {
      DateTime date = new DateTime(aDate.Year, aDate.Month, aDate.Day);
      using (DalHarness harness = new DalHarness())
      {
        string query = string.Format(@"
select MAX(ID) as MaxID
from Scheduled_OrderDetails
where (TARGET_DATE >= '{0}' and TARGET_DATE< '{1}')", date, date.AddDays(1));

        DataTable dt = harness.Execute(query);
        int max = DalConst.KEY_UNDEFINED;
        if (dt.Rows.Count > 0 && int.TryParse(dt.Rows[0]["MaxID"].ToString(), out max))
        {
        }

        return max;
      }
    }
  }
}
