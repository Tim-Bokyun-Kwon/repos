using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Rendering.Settings
{

  public class EmployeeTipAndWorkHours
  {
    public DAL_EN_Employees Employee { get; set; }
    public double Tips = 0;
    public double Wage = 0;
    public double Hours = 0;
  }

  public class BLP_WorkHours
  {
    public BLP_WorkHours()
    {
    }

    private const double TransactionRate = 0.90;

    public DAL_EN_Employees GetEmployeeByName(string aName)
    {
      using (DalHarness harness = new DalHarness())
      {
        DAL_EN_Employees emp = new DAL_EN_Employees();
        emp.NAME.Value = aName;
        List<FilterOption> filters = new List<FilterOption>();
        FilterOption emName = new FilterOption() { Field = emp.NAME, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
        filters.Add(emName);
        harness.Read(emp, filters);

        return emp;
      }
    }

    public List<DAL_EN_WorkHours> GetEmployeeWorkHours(string aName, DateTime aStartDate, DateTime anEndDate)
    {
      List<DAL_EN_WorkHours> result = new List<DAL_EN_WorkHours>();

      DAL_EN_Employees emp = GetEmployeeByName(aName);
      if (emp.PKEY.Value > 0)
      {
        List<FilterOption> filters = new List<FilterOption>();
        DAL_EN_WorkHours wHours = new DAL_EN_WorkHours();
        wHours.START_TIME.Value = aStartDate;
        wHours.END_TIME.Value = anEndDate.AddDays(1).AddMinutes(-1);
        wHours.ID_EMPLOYEES.Value = emp.PKEY.Value;
        FilterOption startFilter = new FilterOption() { Field = wHours.START_TIME, OPBefore = FieldOperator.And, Operator = FieldOperator.GraterThanEqual };
        filters.Add(startFilter);
        FilterOption endFilter = new FilterOption() { Field = wHours.END_TIME, OPBefore = FieldOperator.And, Operator = FieldOperator.LessThanEqual };
        filters.Add(endFilter);
        FilterOption empFilter = new FilterOption() { Field = wHours.ID_EMPLOYEES, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
        filters.Add(empFilter);

        using (DalHarness harness = new DalHarness())
        {
          List<DalEntity> hours = harness.ReadEntities(wHours, filters);
          result.AddRange(hours.ConvertAll(x => x as DAL_EN_WorkHours));
        }
      }

      return result;
    }

    private class TipCheckoutTime
    {
      public DateTime Start { get; set; }
      public DateTime End { get; set; }
      public double Tips = 0;
      public double WorkHours = 0;

      public bool IsTimeIn(DateTime aTime)
      {
        return aTime.CompareTo(Start) >= 0 && aTime.CompareTo(End) <= 0;
      }

      public override int GetHashCode()
      {
        return (Start.ToString() + "_" + End.Ticks.ToString()).GetHashCode();
      }

      public override bool Equals(object obj)
      {
        if (obj is TipCheckoutTime)
        {
          TipCheckoutTime tipTime = obj as TipCheckoutTime;

          return this.Start.CompareTo(tipTime.Start) == 0 && this.End.CompareTo(tipTime.End) == 0;
        }

        return false;
      }
    }

    private List<TipCheckoutTime> GetTipCheckTimes(List<DateTime> aTimeCheckTimes, DateTime aStartDate, DateTime anEndDate)
    {
      List<TipCheckoutTime> result = new List<TipCheckoutTime>();
      aTimeCheckTimes.Sort((T1, T2) => T1.CompareTo(T2));
      DateTime startDateTracer = aStartDate;
      while (startDateTracer.CompareTo(anEndDate) <= 0)
      {
        DateTime start = startDateTracer;
        DateTime end = start.AddDays(1).AddMinutes(-1);

        foreach (DateTime checkTime in aTimeCheckTimes)
        {
          DateTime adjustCheckTime = checkTime.AddSeconds(-1);
          DateTime tipTime = new DateTime(start.Year, start.Month, start.Day, adjustCheckTime.Hour, adjustCheckTime.Minute, adjustCheckTime.Second);
          result.Add(new TipCheckoutTime() { Start = start, End = tipTime });
          start = tipTime.AddSeconds(1);
        }
        result.Add(new TipCheckoutTime() { Start = start, End = end });

        startDateTracer = startDateTracer.AddDays(1);
      }

      return result;
    }

    private List<DateTime> RetrieveTipCheckTimes()
    {
      List<DateTime> result = new List<DateTime>();
      result.Add(new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 15, 0, 0));
      result.Add(new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 17, 0, 0));
      result.Add(new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 19, 0, 0));
      result.Add(new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 21, 0, 0));
      //result.Add(new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 15, 0, 0));
      //result.Add(new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, 18, 0, 0));

      return result;
    }


    private Dictionary<int, List<TipCheckoutTime>> RetrieveWorkHours(DateTime aStartDate, DateTime anEndDate, List<DateTime> aCheckoutTimes)
    {
      List<FilterOption> filters = new List<FilterOption>();
      DAL_EN_WorkHours wHours = new DAL_EN_WorkHours();
      wHours.START_TIME.Value = aStartDate;
      wHours.END_TIME.Value = anEndDate.AddDays(1).AddMinutes(-1);
      FilterOption startFilter = new FilterOption() { Field = wHours.START_TIME, OPBefore = FieldOperator.And, Operator = FieldOperator.GraterThanEqual };
      filters.Add(startFilter);
      FilterOption endFilter = new FilterOption() { Field = wHours.END_TIME, OPBefore = FieldOperator.And, Operator = FieldOperator.LessThanEqual };
      filters.Add(endFilter);

      Dictionary<int, List<TipCheckoutTime>> workHoursLookup = new Dictionary<int, List<TipCheckoutTime>>();
      using (DalHarness harness = new DalHarness())
      {
        List<DalEntity> hours = harness.ReadEntities(wHours, filters);
        foreach (DalEntity hour in hours)
        {
          DAL_EN_WorkHours workHour = hour as DAL_EN_WorkHours;
          if (!workHoursLookup.ContainsKey(workHour.ID_EMPLOYEES.Value))
          {
            workHoursLookup[workHour.ID_EMPLOYEES.Value] = GetTipCheckTimes(aCheckoutTimes, aStartDate, anEndDate);
          }
          DateTime start = new DateTime(workHour.START_TIME.Value.Year, workHour.START_TIME.Value.Month, workHour.START_TIME.Value.Day, workHour.START_TIME.Value.Hour, 0, 0);
          TimeSpan startDiff = start.AddHours(1) - workHour.START_TIME.Value;
          if (startDiff.TotalHours > 0 && startDiff.TotalHours < 1)
          {
            TipCheckoutTime beginningtime = workHoursLookup[workHour.ID_EMPLOYEES.Value].Find(x => x.IsTimeIn(start));
            beginningtime.WorkHours += startDiff.TotalHours;
            start = start.AddHours(1);
          }

          DateTime end = new DateTime(workHour.END_TIME.Value.Year, workHour.END_TIME.Value.Month, workHour.END_TIME.Value.Day, workHour.END_TIME.Value.Hour, 0, 0);
          TimeSpan endDiff = workHour.END_TIME.Value - end;
          TipCheckoutTime endingtime = workHoursLookup[workHour.ID_EMPLOYEES.Value].Find(x => x.IsTimeIn(end));
          endingtime.WorkHours += endDiff.TotalHours;

          while (start.CompareTo(end) < 0)
          {
            TipCheckoutTime time = workHoursLookup[workHour.ID_EMPLOYEES.Value].Find(x => x.IsTimeIn(start));
            time.WorkHours++;
            start = start.AddHours(1);
          }
        }
      }

      return workHoursLookup;
    }


    private Dictionary<DateTime, List<TipCheckoutTime>> RetrieveTips(DateTime aStartDate, DateTime anEndDate, List<DateTime> aCheckoutTimes)
    {
      DAL_EN_OrderDetails orderDetailsEn = new DAL_EN_OrderDetails();
      List<FilterOption> filter = new List<FilterOption>();
      FilterOption dateLow = new FilterOption();
      dateLow.Field = orderDetailsEn.DATE.Clone();
      dateLow.Field.ValueAsString = aStartDate.ToString();
      dateLow.OPBefore = FieldOperator.And;
      dateLow.Operator = FieldOperator.GraterThanEqual;
      filter.Add(dateLow);

      FilterOption dateHigh = new FilterOption();
      dateHigh.Field = orderDetailsEn.DATE.Clone();
      dateHigh.Field.ValueAsString = anEndDate.AddDays(1).ToString();
      dateHigh.OPBefore = FieldOperator.And;
      dateHigh.Operator = FieldOperator.LessThan;
      filter.Add(dateHigh);

      FilterOption statusPaid = new FilterOption();
      statusPaid.Field = orderDetailsEn.STATUS;
      statusPaid.Field.ValueAsString = ((int)Ref_Order_Status.FinishPayment).ToString();
      statusPaid.OPBefore = FieldOperator.And;
      statusPaid.Operator = FieldOperator.Equal;
      filter.Add(statusPaid);

      Dictionary<DateTime, List<TipCheckoutTime>> tips = new Dictionary<DateTime, List<TipCheckoutTime>>();
      using (DalHarness harness = new DalHarness())
      {
        List<DalEntity> orderedDetails = harness.ReadEntities(orderDetailsEn, filter);
        foreach (DalEntity en in orderedDetails)
        {
          DAL_EN_OrderDetails od = en as DAL_EN_OrderDetails;
          //tips
          if (od.ID_TIP.Value > 0)
          {
            DAL_EN_Tips tip = new DAL_EN_Tips() { ParentKey = od.PKEY.Value };
            List<DalEntity> enTips = harness.ReadEntities(tip);
            foreach (DalEntity entip in enTips)
            {
              tip = entip as DAL_EN_Tips;
              DateTime tipDate = new DateTime(od.DATE.Value.Year, od.DATE.Value.Month, od.DATE.Value.Day, 0, 0, 0);
              if (!tips.ContainsKey(tipDate))
              {
                tips[tipDate] = GetTipCheckTimes(aCheckoutTimes, tipDate, tipDate);
              }

              TipCheckoutTime tipTime = tips[tipDate].Find(x => x.IsTimeIn(od.DATE.Value));
              if (tipTime != null)
              {
                tipTime.Tips += tip.AMOUNT.Value * TransactionRate;
              }
            }
          }
        }
      }

      return tips;
    }

    public List<EmployeeTipAndWorkHours> CalcTipsAndPayment(DateTime aStartDate, DateTime anEndDate)
    {
      List<EmployeeTipAndWorkHours> result = new List<EmployeeTipAndWorkHours>();
      List<DateTime> checkoutTimes = RetrieveTipCheckTimes();
      DAL_EN_Employees enEmp = new DAL_EN_Employees();
      FilterOption activeEmp = new FilterOption() { Field = enEmp.IsActive, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
      activeEmp.Field.ValueAsString = "True";

      using (DalHarness harness = new DalHarness())
      {
        List<DalEntity> allEmps = harness.ReadEntities(enEmp, new List<FilterOption>() { activeEmp });

        Dictionary<int, DAL_EN_Employees> employeeLookup = allEmps.ToDictionary(x => x.Key, x => x as DAL_EN_Employees);
        Dictionary<int, List<TipCheckoutTime>> workHours = RetrieveWorkHours(aStartDate, anEndDate, checkoutTimes);
        Dictionary<DateTime, List<TipCheckoutTime>> tips = RetrieveTips(aStartDate, anEndDate, checkoutTimes);

        foreach (DAL_EN_Employees employee in employeeLookup.Values)
        {
          if (!workHours.ContainsKey(employee.Key))
            continue;

          foreach (TipCheckoutTime workHour in workHours[employee.Key])
          {
            DateTime workDate = new DateTime(workHour.Start.Year, workHour.Start.Month, workHour.Start.Day);
            if (!tips.ContainsKey(workDate))
              continue;

            List<TipCheckoutTime> tip = tips[workDate];
            TipCheckoutTime tipTime = tip.Find(x => x.IsTimeIn(workHour.Start));
            if (tipTime != null)
            {
              tipTime.WorkHours += workHour.WorkHours * employee.TIP_RATE.Value;
            }
          }
        }

        foreach (DAL_EN_Employees employee in employeeLookup.Values)
        {
          EmployeeTipAndWorkHours emp = new EmployeeTipAndWorkHours() { Employee = employee };
          result.Add(emp);
          if (!workHours.ContainsKey(employee.Key))
            continue;

          foreach (TipCheckoutTime workHour in workHours[employee.Key])
          {
            DateTime workDate = new DateTime(workHour.Start.Year, workHour.Start.Month, workHour.Start.Day);
            if (tips.ContainsKey(workDate))
            {
              List<TipCheckoutTime> tip = tips[workDate];
              TipCheckoutTime tipTime = tip.Find(x => x.IsTimeIn(workHour.Start));

              double tipValue = tipTime.WorkHours == 0 ? 0 : tipTime.Tips * (workHour.WorkHours / tipTime.WorkHours) * employee.TIP_RATE.Value;
              emp.Tips += tipValue;
            }
            emp.Hours += workHour.WorkHours;
            emp.Wage += workHour.WorkHours * employee.HOUR_RATE.Value;
          }
        }
      }

      return result;
    }
  }
}
