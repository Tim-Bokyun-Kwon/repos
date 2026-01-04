using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Ordering.StoreCredit;
using System;
using System.Drawing;
using System.Drawing.Printing;

namespace M3.Printing.Receipt
{
    public class Printing_Receipt : Print_Items
    {

        public Printing_Receipt() : base()
        {
        }

        private Font logoNameFont;

        public override int PrintID => 2;
        private const int FontSize = 10;
        private const int PRICE_X = 210;
        private const int ORDER_NUMBER_X = 120;


        public override void Print(object sender, PrintPageEventArgs ev)
        {
            try
            {
                //ErrorLog.LogMessage("Started printing for Printing_Receipt");
                float yPos = 5;
                float xPos = 5;
                printFont = new Font("Calibri", FontSize);
                logoNameFont = new Font("Calibri", FontSize + 5);
                //logoName.Bold = true;

                ev.Graphics.DrawString(string.Format("Order Number:"), printFont, System.Drawing.Brushes.Black, xPos, yPos);
                ev.Graphics.DrawString(string.Format("{0}", OrderNumber), logoNameFont, System.Drawing.Brushes.Black, ORDER_NUMBER_X, yPos);
                yPos += FontSize + 20;
                ev.Graphics.DrawString(fCompanyName, logoNameFont, System.Drawing.Brushes.Black, 80, yPos);
                yPos += FontSize + 25;
                ev.Graphics.DrawString(fCompanyAddress, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                yPos += FontSize + 5;
                ev.Graphics.DrawString(string.Format("Phone: {0}", fCompanyContact), printFont, System.Drawing.Brushes.Black, xPos, yPos);

                //start pringting items ordered
                yPos += FontSize + 15;
                ev.Graphics.DrawString(string.Format("Order Date: {0}", DateTime.Now), printFont, System.Drawing.Brushes.Black, xPos, yPos);
                if (OrderType == Ref_Order_Type.Schedule && ScheduledOrderDetails != null)
                {
                    yPos += FontSize + 20;
                    ev.Graphics.DrawString(string.Format("Scheduled: {0}", ScheduledOrderDetails.TARGET_DATE.Value), new Font("Calibri", 12), System.Drawing.Brushes.Black, xPos, yPos);
                    yPos += FontSize + 10;
                }

                double subTotal = 0;

                foreach (PrintInfo info in OrderList)
                {
                    //need to filter items based on printer id assigned on menu and sub_menu

                    yPos += FontSize + 10;
                    double menuPrice = info.Menu.PRICE.Value * info.Count;
                    subTotal += menuPrice;
                    string text = string.Format("{0}   {1}", Math.Round(info.Count, 2, MidpointRounding.ToEven), info.Menu.NAME.Value);
                    ev.Graphics.DrawString(text, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                    ev.Graphics.DrawString("$" + Math.Round(menuPrice, 2, MidpointRounding.ToEven), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);

                    foreach (DAL_EN_Sub_Menu subMenu in info.SubMenu)
                    {
                        yPos += FontSize + 5;
                        double subMenuPrice = subMenu.PRICE.Value * info.Count;
                        subTotal += subMenuPrice;
                        string subMenuText = string.Format("    -{0}", subMenu.NAME.Value, subMenu.PRICE.Value);
                        ev.Graphics.DrawString(subMenuText, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                        if (!StoreCreditManager.IsStoreCreditCategory(info.Menu.ID_CAT.Value))
                        {
                            ev.Graphics.DrawString("$" + Math.Round(subMenuPrice, 2, MidpointRounding.ToEven), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);
                        }
                    }
                }
                yPos += 20;
                ev.Graphics.DrawString("_____________________________________________", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                yPos += 40;
                ev.Graphics.DrawString("SubTotal:", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                ev.Graphics.DrawString(string.Format("${0:0.00}", Math.Round(subTotal, 2, MidpointRounding.ToEven)), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);
                yPos += 20;
                double tax = subTotal * Processor_Transaction_Fees.TaxRate;
                ev.Graphics.DrawString("Tax:", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                ev.Graphics.DrawString(string.Format("${0:0.00}", Math.Round(tax, 2, MidpointRounding.ToEven)), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);
                double tip = 0;
                if (Tips != null)
                {
                    yPos += 20;
                    ev.Graphics.DrawString("Tip:", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                    ev.Graphics.DrawString(string.Format("${0:0.00}", Tips.AMOUNT.Value), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);
                    tip = Tips.AMOUNT.Value;
                }

                yPos += 20;
                ev.Graphics.DrawString("Total:", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                ev.Graphics.DrawString(string.Format("${0:0.00}", Math.Round(subTotal + tax + tip, 2, MidpointRounding.ToEven)), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);


                //ErrorLog.LogMessage("Finished printing for Printing_Receipt");
            }
            catch (Exception e)
            {
                M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
            }
            finally
            {
                //Process_Printing.NotifyFinishPrint(PrintName);
                ev.HasMorePages = false;
            }
        }
    }
}
