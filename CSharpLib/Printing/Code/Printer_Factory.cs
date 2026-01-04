using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Printing.Receipt
{
  public class Printer_Factory
  {
    private static Dictionary<int, Print_Items> fPrinters;

    static Printer_Factory()
    {
      fPrinters = new Dictionary<int, Print_Items>();
    }

    public static void RegisterPrinters()
    {
      Print_Orders_for_Cook cook = new Print_Orders_for_Cook();
      fPrinters[cook.PrintID] = cook;
      Printing_Receipt receipt = new Printing_Receipt();
      fPrinters[receipt.PrintID] = receipt;

      Printing_ReceiptManagerment management = new Printing_ReceiptManagerment();
      fPrinters[management.PrintID] = management;
    }

    public static Print_Items GetPrinter(int anId)
    {
      if (fPrinters.ContainsKey(anId))
      {
        return fPrinters[anId];
      }

      return null;
    }
  }
}
