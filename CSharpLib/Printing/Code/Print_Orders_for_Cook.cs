using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.StoreCredit;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Printing.Receipt
{
    public class Print_Orders_for_Cook : Print_Items
    {
        public override int PrintID => 1;
        private List<PrintInfo> fActualPrintItems = new List<PrintInfo>();
        public Print_Orders_for_Cook() : base()
        {
        }

        public Ref_Order_Status Status { get; set; }

        public override bool HasPrinterbleItems()
        {
            fActualPrintItems = OrderList.FindAll(x => x.Menu.ID_CAT.Value != 4 && !StoreCreditManager.IsStoreCreditCategory(x.Menu.ID_CAT.Value));

            return fActualPrintItems.Count > 0;
        }

        private const int FontSize = 15;
        private Font logoNameFont;

        public override void Print(object sender, PrintPageEventArgs ev)
        {
            try
            {
                //ErrorLog.LogMessage("Started printing for Print_Orders_for_Cook");
                printFont = new Font("Calibri", FontSize);
                logoNameFont = new Font("Calibri", FontSize + 5);
                HasPrinterbleItems();

                if (fActualPrintItems.Count == 0)
                    return;

                //float linesPerPage = 0;
                float yPos = 5;
                float xPos = 5;
                //int count = 0;
                //float leftMargin = ev.MarginBounds.Left;
                //float topMargin = ev.MarginBounds.Top;
                ////36 characters are max
                //string line = "1234567890123456789012345678901234567890123456789";
                //// Calculate the number of lines per page.
                //linesPerPage = ev.MarginBounds.Height / printFont.GetHeight(ev.Graphics);

                //yPos = topMargin + (count * printFont.GetHeight(ev.Graphics));
                //ev.Graphics.DrawString(line, printFont, System.Drawing.Brushes.Black,
                //	 0, 0, new StringFormat());

                ev.Graphics.DrawString(string.Format("Order Number: {0}", OrderNumber), printFont, System.Drawing.Brushes.Black, xPos, yPos);

                if ((OrderType == Ref_Order_Type.Delievery) && !string.IsNullOrEmpty(DeliveryNumber))
                {
                    yPos += FontSize + 20;
                    ev.Graphics.DrawString(string.Format("{1}: {0}", DeliveryNumber, SelectedDelivery.ToString()), logoNameFont, System.Drawing.Brushes.Black, xPos, yPos);
                    yPos += FontSize + 10;
                }
                else if (OrderType == Ref_Order_Type.Schedule && ScheduledOrderDetails != null)
                {
                    yPos += FontSize + 20;
                    ev.Graphics.DrawString(string.Format("Scheduled: {0}", ScheduledOrderDetails.TARGET_DATE.Value), new Font("Calibri", 12), System.Drawing.Brushes.Black, xPos, yPos);
                }

                if (Status == Ref_Order_Status.Void)
                {
                    yPos += 25;
                    ev.Graphics.DrawString(string.Format("VOID", DateTime.Now), new Font("Calibri", FontSize + 10), System.Drawing.Brushes.Black, xPos, yPos);
                    yPos += 10;
                }

                yPos += 20;
                ev.Graphics.DrawString(string.Format("Order Date: {0}", DateTime.Now), printFont, System.Drawing.Brushes.Black, xPos, yPos);
                yPos += 20;
                ev.Graphics.DrawString("_______________________________________________", printFont, System.Drawing.Brushes.Black, xPos, yPos);

                foreach (PrintInfo info in fActualPrintItems)
                {
                    //need to filter items based on printer id assigned on menu and sub_menu

                    for (int idx = 0; idx < info.Count; idx++)
                    {
                        yPos += FontSize + 10;
                        string text = string.Format("{0}   {1}", 1, info.Menu.NAME.Value);
                        ev.Graphics.DrawString(text, printFont, System.Drawing.Brushes.Black, xPos, yPos);

                        foreach (DAL_EN_Sub_Menu subMenu in info.SubMenu)
                        {
                            yPos += FontSize + 5;
                            string subMenuText = string.Format("    -{0}", subMenu.NAME.Value);
                            ev.Graphics.DrawString(subMenuText, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                        }

                        if (info.Comment != null && !string.IsNullOrEmpty(info.Comment.MESSAGE.Value))
                        {
                            yPos += FontSize + 10;
                            StringFormat format = new StringFormat() { FormatFlags = StringFormatFlags.FitBlackBox };
                            RectangleF rec = new RectangleF(xPos, yPos, 300, 800);
                            ev.Graphics.DrawString(" - " + info.Comment.MESSAGE.Value, printFont, System.Drawing.Brushes.Black, rec, format);
                        }
                    }
                    if (info.Count > 1)
                    {
                        yPos += FontSize + 10;
                        string totaltext = $"Total: {info.Count} of {info.Menu.NAME.Value}";
                        ev.Graphics.DrawString(totaltext, printFont, System.Drawing.Brushes.Black, xPos, yPos);
                    }
                    yPos += 20;
                    ev.Graphics.DrawString("_______________________________________________", printFont, System.Drawing.Brushes.Black, xPos, yPos);
                }

                yPos += 40;
                if (!string.IsNullOrEmpty(Comments))
                {
                    StringFormat format = new StringFormat() { FormatFlags = StringFormatFlags.FitBlackBox };
                    RectangleF rec = new RectangleF(xPos, yPos, 300, 800);
                    ev.Graphics.DrawString(Comments, printFont, System.Drawing.Brushes.Black, rec, format);
                }



                //DataMatrix
                //ev.Graphics.DrawImage()
                //count++;
                //}

                // If more lines exist, print another page.
                //if (line != null)
                //	ev.HasMorePages = true;
                //else
                //ErrorLog.LogMessage("Finished printing for Print_Orders_for_Cook");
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
