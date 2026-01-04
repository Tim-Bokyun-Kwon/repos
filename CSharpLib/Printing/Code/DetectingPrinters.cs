using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace M3.Printing.Receipt
{
  public class DetectingPrinters
  {
    private Font printFont;

    public string[] DetectPrinters()
    {
      ManagementObjectSearcher printerQuery = new ManagementObjectSearcher("SELECT * from Win32_Printer");
      foreach (ManagementBaseObject printer in printerQuery.Get())
      {
        object name = printer.GetPropertyValue("Name");
        object status = printer.GetPropertyValue("Status");
        object isDefault = printer.GetPropertyValue("Default");
        object isNetworkPrinter = printer.GetPropertyValue("Network");

        Console.WriteLine("{0} (Status: {1}, Default: {2}, Network: {3}",
                    name, status, isDefault, isNetworkPrinter);
      }

      printFont = new Font("Arial", 10);
      PrintDocument pd = new PrintDocument();
      pd.PrinterSettings.PrinterName = "POS-80-MUNBYN";
      Printing_Receipt pr = new Printing_Receipt();

      pd.PrintPage += new PrintPageEventHandler(pr.Print);
      // Print the document.
      pd.Print();

      return new string[] { };
    }
  }
}
