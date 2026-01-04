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

namespace M3.Printing.Receipt
{
  public class Print_SalesSummary : Print_Items
  {
    public class DeliveryPrintInfo
    {
      public DeliveryBase SelectedDelivery { get; set; }
      public double Sales { get; set; }
      public double TransactionTax { get; set; }
      public double TransactionFee { get; set; }
    }

    public class SalesSummaryPrintInfo
    {
      public DateTime Start { get; set; }
      public DateTime End { get; set; }
      public double SalesTotal { get; set; }
      public double Tax { get; set; }
      public double InStoreSales { get; set; }
      public double CreditCardTransactionFee { get; set; }
      public List<DeliveryPrintInfo> Delivery { get; set; }
      public Dictionary<string, int> SalesItems { get; set; }
    }

    private SalesSummaryPrintInfo fSalesInfo;
    public Print_SalesSummary(SalesSummaryPrintInfo aSalesInfo) : base()
    {
      fSalesInfo = aSalesInfo;
    }



    private Font logoNameFont;

    public override int PrintID => 2;
    private const int FontSize = 10;
    private const int PRICE_X = 210;
    private const int ORDER_NUMBER_X = 120;
    private const int VALUE_OFFSET_X_AXIS = 180;


    public override void Print(object sender, PrintPageEventArgs ev)
    {
      try
      {
        float yPos = 5;
        float xPos = 5;
        printFont = new Font("Calibri", FontSize);
        logoNameFont = new Font("Calibri", FontSize + 5);
        //logoName.Bold = true;

        ev.Graphics.DrawString("LooBapBap", logoNameFont, System.Drawing.Brushes.Black, 80, yPos);
        yPos += FontSize + 25;
        ev.Graphics.DrawString("#104 - 280 Lester St. Waterloo", printFont, System.Drawing.Brushes.Black, xPos, yPos);
        yPos += FontSize + 5;
        ev.Graphics.DrawString("Phone: (519) 883 - 4747", printFont, System.Drawing.Brushes.Black, xPos, yPos);

        //start pringting items ordered
        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Format("Sales Period"), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);
        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Format("{0} ~ {1}", fSalesInfo.Start.ToShortDateString(), fSalesInfo.End.ToShortDateString()), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);


        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Format("Sales Total:"), printFont, System.Drawing.Brushes.Black, xPos, yPos);
        ev.Graphics.DrawString(string.Format("${0:0,0.00}", fSalesInfo.SalesTotal), printFont, System.Drawing.Brushes.Black, xPos + VALUE_OFFSET_X_AXIS, yPos);
        yPos += FontSize + 5;
        ev.Graphics.DrawString(string.Format("Total HST/GST:"), printFont, System.Drawing.Brushes.Black, xPos, yPos);
        ev.Graphics.DrawString(string.Format("${0:0,0.00}", fSalesInfo.Tax), printFont, System.Drawing.Brushes.Black, xPos + VALUE_OFFSET_X_AXIS, yPos);
        yPos += FontSize + 15;

        ev.Graphics.DrawString(string.Format("Sales Details"), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);
        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Format("In Store Sales:"), printFont, System.Drawing.Brushes.Black, xPos, yPos);
        ev.Graphics.DrawString(string.Format("${0:0,0.00}", fSalesInfo.InStoreSales), printFont, System.Drawing.Brushes.Black, xPos + VALUE_OFFSET_X_AXIS, yPos);
        yPos += FontSize + 10;
        ev.Graphics.DrawString(string.Format("Delivery Sale"), printFont, System.Drawing.Brushes.Black, xPos, yPos);

        foreach (DeliveryPrintInfo delInfo in fSalesInfo.Delivery)
        {
          yPos += FontSize + 5;
          ev.Graphics.DrawString(string.Format("{0} Sales:", delInfo.SelectedDelivery.ToString()), printFont, System.Drawing.Brushes.Black, xPos, yPos);
          ev.Graphics.DrawString(string.Format("${0:0,0.00}", delInfo.Sales), printFont, System.Drawing.Brushes.Black, xPos + VALUE_OFFSET_X_AXIS, yPos);
        }

        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Format("Transaction Fee Details"), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);

        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Format("Credit/Debit card fee:"), printFont, System.Drawing.Brushes.Black, xPos, yPos);
        ev.Graphics.DrawString(string.Format("${0:0,0.00}", fSalesInfo.CreditCardTransactionFee), printFont, System.Drawing.Brushes.Black, xPos + VALUE_OFFSET_X_AXIS, yPos);

        foreach (DeliveryPrintInfo delInfo in fSalesInfo.Delivery)
        {
          yPos += FontSize + 5;
          ev.Graphics.DrawString(string.Format("{0} fee: ${1:0,0.00}", delInfo.SelectedDelivery.ToString(), delInfo.TransactionFee), printFont, System.Drawing.Brushes.Black, xPos, yPos);
          ev.Graphics.DrawString(string.Format("Tax: ${0:0,0.00}", delInfo.TransactionTax), printFont, System.Drawing.Brushes.Black, xPos + VALUE_OFFSET_X_AXIS, yPos);
        }

        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Format("Items Sold"), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);


        yPos += FontSize + 10;
        foreach (KeyValuePair<string, int> item in fSalesInfo.SalesItems)
        {
          yPos += FontSize + 5;
          ev.Graphics.DrawString(string.Format("{0}:", item.Key, item.Value), printFont, System.Drawing.Brushes.Black, xPos, yPos);
          ev.Graphics.DrawString(string.Format("{0} ea", item.Value), printFont, System.Drawing.Brushes.Black, xPos + VALUE_OFFSET_X_AXIS, yPos);
        }

        yPos += FontSize + 15;
        ev.Graphics.DrawString(string.Empty, logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);

        ev.HasMorePages = false;
      }
      catch (Exception e)
      {
        e.ToString();
      }
    }
  }
}
