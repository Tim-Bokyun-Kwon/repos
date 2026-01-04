using System;

namespace M3.Payroll
{
  public class PayrollInfo
  {
    private const string DefaultProvince = "ONTARIO";
    private const string DefaultPayPeriodFrequency = "SEMI_MONTHLY";

    public string EmployeeName { get; set; }

    public string EmployerName { get; set; }

    public DateTime DateTime { get; set; }

    public double PayAmount { get; set; }

    public string Province { get; set; } = DefaultProvince;

    public string PayPeriodFrequency { get; set; } = DefaultPayPeriodFrequency;
  }
}
