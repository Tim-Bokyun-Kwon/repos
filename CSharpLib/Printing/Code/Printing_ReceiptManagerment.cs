using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Ordering.StoreCredit;
using System;
using System.Drawing;
using System.Drawing.Printing;

namespace M3.Printing.Receipt
{
    public class Printing_ReceiptManagerment : Print_Items
    {
        public const int ID = 3;
        public Printing_ReceiptManagerment() : base()
        {
        }

        private Font logoNameFont;

        public override int PrintID => ID;
        private const int FontSize = 10;
        private const int PRICE_X = 210;

        public string ContactNumber = string.Empty;



        public override void Print(object sender, PrintPageEventArgs ev)
        {
            try
            {
                //ErrorLog.LogMessage("Started printing for Printing_ReceiptManagerment");
                float yPos = 5;
                float xPos = 5;
                printFont = new Font("Calibri", FontSize);
                logoNameFont = new Font("Calibri", FontSize + 5);
                //logoName.Bold = true;

                //start pringting items ordered
                ev.Graphics.DrawString(string.Format("Order Number: {0}", OrderNumber), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);

                if ((OrderType == Ref_Order_Type.Delievery) && !string.IsNullOrEmpty(DeliveryNumber))
                {
                    yPos += FontSize + 25;
                    ev.Graphics.DrawString(string.Format("{1}: {0}", DeliveryNumber, SelectedDelivery.ToString()), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);
                }
                else if (OrderType == Ref_Order_Type.Schedule && ScheduledOrderDetails != null)
                {
                    yPos += FontSize + 20;
                    ev.Graphics.DrawString(string.Format("Scheduled: {0}", ScheduledOrderDetails.TARGET_DATE.Value), new Font("Calibri", 12), System.Drawing.Brushes.Black, xPos, yPos);
                    yPos += FontSize + 10;
                }

                yPos += FontSize + 20;
                ev.Graphics.DrawString(string.Format("Status: {0}", Process_Printing.GetStatusDisplay(OrderDetails.STATUS.Value)), printFont, System.Drawing.Brushes.Black, xPos, yPos);

                if (!string.IsNullOrEmpty(ContactNumber))
                {
                    yPos += FontSize + 15;
                    ev.Graphics.DrawString(string.Format("Contact Number: {0}", ContactNumber), printFont, System.Drawing.Brushes.Black, xPos, yPos);
                }

                yPos += FontSize + 15;
                ev.Graphics.DrawString(fCompanyName, printFont, System.Drawing.Brushes.Black, 100, yPos);
                yPos += FontSize + 15;
                ev.Graphics.DrawString(fCompanyAddress, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                yPos += FontSize + 5;
                ev.Graphics.DrawString(string.Format("Phone: {0}", fCompanyContact), printFont, System.Drawing.Brushes.Black, xPos, yPos);
                yPos += FontSize + 15;

                //start pringting items ordered
                yPos += FontSize + 15;
                ev.Graphics.DrawString(string.Format("Order Date: {0}", DateTime.Now), printFont, System.Drawing.Brushes.Black, xPos, yPos);

                double subTotal = 0;
                double tax = 0;

                foreach (PrintInfo info in OrderList)
                {
                    //need to filter items based on printer id assigned on menu and sub_menu

                    yPos += FontSize + 10;
                    double menuPrice = info.Menu.PRICE.Value * info.Count;
                    subTotal += menuPrice;
                    if (!StoreCreditManager.IsStoreCreditCategory(info.Menu.ID_CAT.Value))
                    {
                        tax += menuPrice * Processor_Transaction_Fees.TaxRate;
                    }
                    string text = string.Format("{0}   {1}", Math.Round(info.Count, 2, MidpointRounding.ToEven), info.Menu.NAME.Value);
                    ev.Graphics.DrawString(text, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                    ev.Graphics.DrawString("$" + Math.Round(menuPrice, 2, MidpointRounding.ToEven), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);

                    foreach (DAL_EN_Sub_Menu subMenu in info.SubMenu)
                    {
                        yPos += FontSize + 5;
                        double subMenuPrice = subMenu.PRICE.Value * info.Count;
                        if (!StoreCreditManager.IsStoreCreditCategory(info.Menu.ID_CAT.Value))
                        {
                            subTotal += subMenuPrice;
                        }
                        string subMenuText = string.Format("    -{0}", subMenu.NAME.Value, subMenu.PRICE.Value);
                        ev.Graphics.DrawString(subMenuText, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                        if (!StoreCreditManager.IsStoreCreditCategory(info.Menu.ID_CAT.Value))
                        {
                            ev.Graphics.DrawString("$" + Math.Round(subMenuPrice, 2, MidpointRounding.ToEven), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);
                        }
                    }

                    if (info.Comment != null && !string.IsNullOrEmpty(info.Comment.MESSAGE.Value))
                    {
                        yPos += FontSize + 10;
                        StringFormat format = new StringFormat() { FormatFlags = StringFormatFlags.FitBlackBox };
                        RectangleF rec = new RectangleF(xPos, yPos, 300, 800);
                        ev.Graphics.DrawString(" - " + info.Comment.MESSAGE.Value, printFont, System.Drawing.Brushes.Black, rec, format);
                    }
                }
                yPos += 20;
                ev.Graphics.DrawString("_____________________________________________", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                yPos += 40;
                ev.Graphics.DrawString("SubTotal:", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                ev.Graphics.DrawString(string.Format("${0:0.00}", Math.Round(subTotal, 2, MidpointRounding.ToEven)), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);
                if (DiscountAmount > 0)
                {
                    yPos += 20;
                    ev.Graphics.DrawString("Dicount:", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                    ev.Graphics.DrawString(string.Format("${0:0.00}", Math.Round(DiscountAmount, 2, MidpointRounding.ToEven)), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);
                }

                yPos += 20;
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
                ev.Graphics.DrawString(string.Format("${0:0.00}", Math.Round(subTotal + tax + tip - DiscountAmount, 2, MidpointRounding.ToEven)), printFont, System.Drawing.Brushes.Black, PRICE_X, yPos);


                if (!string.IsNullOrEmpty(Comments))
                {
                    yPos += 40;
                    ev.Graphics.DrawString("_____________________________________________", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                    yPos += 20;
                    StringFormat format = new StringFormat() { FormatFlags = StringFormatFlags.FitBlackBox };
                    RectangleF rec = new RectangleF(xPos, yPos, 300, 800);
                    ev.Graphics.DrawString(Comments, printFont, System.Drawing.Brushes.Black, rec, format);
                }

                //ErrorLog.LogMessage("Finished printing for Printing_ReceiptManagerment");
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
