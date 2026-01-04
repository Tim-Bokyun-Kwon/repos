using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace M3.Printing.Receipt
{
  public abstract class Print_Items
  {
    protected Font printFont;
    public List<PrintInfo> OrderList;
    public int OrderNumber = 0;
    public DAL_EN_Tips Tips { get; set; }
    public abstract int PrintID { get; }
    public DAL_EN_Ref_Printer refPrinter;
    protected Button fBtn;

    public DAL_EN_OrderDetails OrderDetails;
    public DAL_EN_Scheduled_OrderDetails ScheduledOrderDetails;
    public Ref_Order_Type OrderType = Ref_Order_Type.None;
    public DeliveryBase SelectedDelivery;
    public string DeliveryNumber = string.Empty;
    public string Comments { get; set; }
    public Dictionary<string, DAL_EN_Comments> ItemComments { get; set; }
    public double DiscountAmount { get; set; } = 0;

    protected static string fCompanyName = string.Empty;
    protected static string fCompanyAddress = string.Empty;
    protected static string fCompanyContact = string.Empty;


    public string PrintName
    {
      get
      {
        return GetPrinterName();
      }
    }

    public static void RegisterCompanyInfo(string aCompanyName, string aCompanyAddress, string aCompanyContact)
    {
      fCompanyName = aCompanyName;
      fCompanyAddress = aCompanyAddress;
      fCompanyContact = aCompanyContact;
    }

    private static Dictionary<int, string> fPrinterLookup;

    static Print_Items()
    {
      fPrinterLookup = new Dictionary<int, string>();
      using (DalHarness harness = new DalHarness())
      {
        List<DalEntity> printers = harness.ReadEntities(new DAL_EN_Ref_Printer());
        foreach (DalEntity printer in printers)
        {
          fPrinterLookup[printer.Key] = printer.Fields["NAME"].ValueAsString;
        }
      }
    }

    public string GetPrinterName()
    {
      if (!fPrinterLookup.ContainsKey(PrintID))
        return string.Empty;

      return fPrinterLookup[PrintID];
    }

    public Print_Items()
    {
      using (DalHarness harness = new DalHarness())
      {
        DalEntity en = harness.Read(new DAL_EN_Ref_Printer() { Key = PrintID }, null);
        refPrinter = en as DAL_EN_Ref_Printer;
      }
      fBtn = new Button();
      fBtn.Content = "Print For Cook";
      fBtn.Click += Print_Click;
    }

    public abstract void Print(object sender, PrintPageEventArgs ev);
    public virtual bool HasPrinterbleItems() { return true; }
    public void Print_Click(object Sender, RoutedEventArgs e)
    {
      PrintDocument pd = new PrintDocument();
      pd.PrinterSettings.PrinterName = refPrinter.NAME.Value;
      //Printing_Receipt pr = new Printing_Receipt();

      pd.PrintPage += new PrintPageEventHandler(Print);
      // Print the document.
      pd.Print();
    }
  }
}
