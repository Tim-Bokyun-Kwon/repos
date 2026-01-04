using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Printing.Receipt;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace M3.SplitBill
{
    public class BillingInfo
    {
        public List<CHK_OrderedItem> ItemsOrdered { get; set; }
        public DAL_EN_OrderDetails OrderDetails { get; set; }
        public Ref_Order_Type OrderType { get; set; }
        public Popup Parent { get; set; }
        public Processor_Updating_Tips TipProcessor { get; set; }
    }


    public delegate void RenderSplitPanel();
    public delegate void ProcessPayment(BillInfo aBillInfo);

    public class Billing
    {
        public Dictionary<int, BillInfo> Bills;
        private List<CHK_OrderedItem> rItemsOrdered;
        private RenderSplitPanel rPanelRenderer;
        private DAL_EN_OrderDetails rOrderDetails;
        private Ref_Order_Type rOrderType = Ref_Order_Type.None;
        private Popup rParent;
        private Processor_Updating_Tips rTipProcessro;

        public Billing(BillingInfo aBillingInfo)
        {
            rItemsOrdered = aBillingInfo.ItemsOrdered;
            rOrderDetails = aBillingInfo.OrderDetails;
            Bills = new Dictionary<int, BillInfo>();
            rOrderType = aBillingInfo.OrderType;
            rParent = aBillingInfo.Parent;
            rTipProcessro = aBillingInfo.TipProcessor;
        }


        private void AdjustPrice(BillInfo aBillInfo)
        {

        }


        private List<PrintInfo> GetPrintInfo(List<OrderedItem> anItemsAdded)
        {
            List<PrintInfo> ordersPrinted = new List<PrintInfo>();
            foreach (OrderedItem oi in anItemsAdded)
            {
                ordersPrinted.Add(new PrintInfo() { Count = oi.Count, Menu = oi.GetMenuOrdered(), SubMenu = oi.GetOrderedSubMenus() });
            }
            ordersPrinted.Sort((T1, T2) => T1.Menu.ID_CAT.Value.CompareTo(T2.Menu.ID_CAT.Value));

            //List<DalEntity> printers = rHarness.ReadEntities(new DAL_EN_Ref_Printer());

            return ordersPrinted;
        }

        private void CustomCustomerPrintOrder(List<OrderedItem> anItemsAdded, DAL_EN_OrderDetails anOrderdetails)
        {
            if (anItemsAdded == null || anItemsAdded.Count == 0)
                return;

            List<PrintInfo> ordersPrinted = GetPrintInfo(anItemsAdded);

            Process_Printing pr = new Process_Printing();
            pr.PrintForCustomer(ordersPrinted, anOrderdetails);
        }


        private BillInfo CurrentProcessingBill;
        private void ProcessPayment(BillInfo aBillInfo)
        {
            CurrentProcessingBill = aBillInfo;
            AdjustPrice(aBillInfo);

            List<OrderedItem> orderedItems = new List<OrderedItem>();
            foreach (KeyValuePair<string, OrderedItem> item in aBillInfo.ItemsSelected)
            {
                OrderedItem newItem = item.Value.Clone();
                newItem.Count = newItem.Count / aBillInfo.SharedNumber[item.Key];
                orderedItems.Add(newItem);
            }

            //print individual 
            CustomCustomerPrintOrder(orderedItems, rOrderDetails);

            PaymentPanelInfo pnlInfo = new PaymentPanelInfo()
            {
                anAmount = aBillInfo.GrandTotal,
                anItemOrdered = orderedItems,
                OrderType = rOrderType,
                Parent = rParent,
                aTipProcessor = rTipProcessro,
                IsSplitBillMode = true
            };
            pnlInfo.CustomFinishHandler += BillFinishHandler;

            PaymentPanel paymentPnl = new PaymentPanel(pnlInfo);
            paymentPnl.Order = rOrderDetails;
            paymentPnl.Render();
        }

        private void BillFinishHandler()
        {
            CurrentProcessingBill.Status = Ref_Order_Status.FinishPayment;
            rPanelRenderer?.Invoke();
        }

        public double CalculateBilledTotal()
        {
            double total = 0;
            foreach (BillInfo bill in Bills.Values)
            {
                total += bill.GrandTotal;
            }

            return Math.Round(total, 2, MidpointRounding.ToEven);
        }

        private double CalculateOrderedItems(List<CHK_OrderedItem> orderedItems)
        {
            double result = 0;
            foreach (var item in orderedItems)
            {
                var price = item.GetItem().Price;
                double tax = price * Processor_Transaction_Fees.TaxRate;
                result += price + tax;

            }

            return Math.Round(result, 2, MidpointRounding.ToEven);
        }
        public double CalculateTotalAmountNeedToPay()
        {
            return CalculateOrderedItems(rItemsOrdered);
        }

        public bool CanChange()
        {
            foreach (BillInfo bill in Bills.Values)
            {
                if (bill.Status == Ref_Order_Status.FinishPayment)
                    return false;
            }

            return true;
        }

        public bool CanProceedPayment()
        {
            double billedTotal = CalculateBilledTotal();
            double needToPayTotal = CalculateTotalAmountNeedToPay();

            return billedTotal == needToPayTotal;
        }

        public void AddBill()
        {
            Bills.Add(Bills.Count, new BillInfo(Bills.Count, rItemsOrdered, rPanelRenderer, ProcessPayment, this));
        }

        public void RemoveBill()
        {
            if (Bills.Count > 0)
            {
                Bills.Remove(Bills.Count - 1);
            }
        }

        public void Render(StackPanel aPanel, RenderSplitPanel aPanelRenderer)
        {
            rPanelRenderer = aPanelRenderer;
            Dictionary<string, int> sharedNumber = new Dictionary<string, int>();
            double itemTotal = 0;
            foreach (CHK_OrderedItem item in rItemsOrdered)
            {
                int count = 0;
                itemTotal += item.GetItem().Price;
                foreach (BillInfo bill in Bills.Values)
                {
                    if (bill.ItemsSelected.ContainsKey(item.ID))
                    {
                        count++;
                    }
                }
                sharedNumber[item.ID] = count;
            }

            double billTotal = 0;
            foreach (BillInfo bill in Bills.Values)
            {
                bill.SharedNumber = sharedNumber;
                billTotal += bill.SubTotal();
            }

            foreach (BillInfo bill in Bills.Values)
            {
                aPanel.Children.Add(bill.Render());
            }
        }
    }
}
