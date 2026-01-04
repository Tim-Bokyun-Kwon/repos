using M3.Dal.App;
using M3.Dal.Entity;
using M3.Ordering.StoreCredit;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.SplitBill
{
    public class BTN_Bill : Button
    {
        public OrderedItem Item;

        public BTN_Bill(OrderedItem anItem, RoutedEventHandler aRemoveHandler)
        {
            Item = anItem;
            Click += aRemoveHandler;
        }
    }

    public class BillInfo
    {
        public Dictionary<string, OrderedItem> ItemsSelected { get; private set; }
        public Dictionary<string, int> SharedNumber { get; set; }
        public int ID { get; set; }
        private List<CHK_OrderedItem> rItemsOrdered;
        private RenderSplitPanel rPanelRenderer;
        public Ref_Order_Status Status = Ref_Order_Status.Placed;
        private ProcessPayment rProcessPayment;
        private Billing fBilling;

        public BillInfo(int anId, List<CHK_OrderedItem> anItemsOrdered, RenderSplitPanel aPanelRenderer, ProcessPayment aProcessPayment, Billing billing)
        {
            ID = anId;
            rItemsOrdered = anItemsOrdered;
            ItemsSelected = new Dictionary<string, OrderedItem>();
            SharedNumber = new Dictionary<string, int>();
            rPanelRenderer = aPanelRenderer;
            rProcessPayment += aProcessPayment;
            fBilling = billing;
        }

        public double Total
        {
            get
            {
                if (ItemsSelected == null || ItemsSelected.Count == 0)
                    return 0;

                double result = 0;
                foreach (OrderedItem item in ItemsSelected.Values)
                {
                    item.Update();
                    int number = SharedNumber[item.OrderItemId];
                    result += number == 0 ? 0 : item.Price / number;
                }

                return result;
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            BTN_Bill bill = sender as BTN_Bill;
            ItemsSelected.Remove(bill.Item.OrderItemId);

            rPanelRenderer?.Invoke();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            BTN_Bill bill = sender as BTN_Bill;
            List<CHK_OrderedItem> checkedItems = rItemsOrdered.FindAll(item => item.IsChecked.Value);
            foreach (CHK_OrderedItem item in checkedItems)
            {
                ItemsSelected[item.ID] = item.GetItem().Clone();
            }

            rPanelRenderer?.Invoke();
        }
        public double SubTotal()
        {
            double total = 0;
            foreach (KeyValuePair<string, OrderedItem> item in ItemsSelected)
            {
                double unitPrice = item.Value.Price / SharedNumber[item.Key];
                total += unitPrice;
            }

            return total;
        }

        public double GrandTotal
        {
            get
            {
                double total = SubTotal();
                double tax = total * Processor_Transaction_Fees.TaxRate;

                return total + tax;
            }
        }

        private void Pay_Click(object sender, RoutedEventArgs e)
        {
            rProcessPayment(this);
        }

        public Border Render()
        {
            bool isFinishPayment = Status == Ref_Order_Status.FinishPayment;
            bool canProceedPayment = fBilling.CanProceedPayment();
            bool canChange = fBilling.CanChange();

            StackPanel panel = new StackPanel();
            panel.MinHeight = 60;
            Border border = Gen_Border.RenderBorder();
            border.Child = panel;
            List<GridInfo> addingInfo = new List<GridInfo>();
            addingInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Bill " + (ID + 1).ToString(), FontSize = 20, Height = 30, HorizontalAlignment = HorizontalAlignment.Left }, Width = 3 });
            Button addBtn = new Button() { Content = "Add" };
            addBtn.Click += Add_Click;
            addBtn.IsEnabled = !isFinishPayment && canChange;
            addingInfo.Add(new GridInfo() { Component = addBtn });

            Grid addRow = Gen_Grid.RenderGrid(addingInfo);
            addRow.Margin = new Thickness(0, 0, 0, 3);

            panel.Children.Add(addRow);
            //info.Add(new GridInfo() { Component = new TextBlock() { Text = ID.ToString() }, Width = 0.1 });
            double total = 0;
            double tax = 0;
            foreach (KeyValuePair<string, OrderedItem> item in ItemsSelected)
            {
                double unitPrice = item.Value.Price / SharedNumber[item.Key];
                total += unitPrice;
                if (!StoreCreditManager.IsStoreCreditCategory(item.Value.Menu.ID_CAT.Value))
                {
                    tax += unitPrice * Processor_Transaction_Fees.TaxRate;
                }

                List<GridInfo> info = new List<GridInfo>();
                info.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", Math.Round(unitPrice, 2, MidpointRounding.ToEven)), FontSize = 15 }, Width = 1 });
                info.Add(new GridInfo() { Component = new TextBlock() { Text = item.Value.MenuName.Text, FontSize = 15 }, Width = 2 });
                info.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, FontSize = 20 }, Width = 0.1 });
                info.Add(new GridInfo() { Component = new BTN_Bill(item.Value, Remove_Click) { Content = "Remove", IsEnabled = !isFinishPayment && canChange }, Width = 0.8 });
                Grid itemRow = Gen_Grid.RenderGrid(info);
                itemRow.Margin = new Thickness(0, 0, 0, 5);
                //itemRow.Height = 20;
                panel.Children.Add(itemRow);
            }
            panel.Children.Add(Gen_Grid.GenEmptyRow(5));

            List<GridInfo> subtotalInfo = new List<GridInfo>();
            subtotalInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Sub Total:", FontSize = 15 } });
            subtotalInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", Math.Round(total, 2, MidpointRounding.ToEven)), FontSize = 15 } });
            subtotalInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty } });
            subtotalInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty } });
            panel.Children.Add(Gen_Grid.RenderGrid(subtotalInfo));

            List<GridInfo> taxInfo = new List<GridInfo>();
            taxInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Tax:", FontSize = 15 } });
            taxInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", Math.Round(tax, 2, MidpointRounding.ToEven)), FontSize = 15 } });
            taxInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty } });
            taxInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty } });
            panel.Children.Add(Gen_Grid.RenderGrid(taxInfo));

            List<GridInfo> grandTotalInfo = new List<GridInfo>();
            double grandTotal = total + tax;
            grandTotalInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Total:", FontSize = 15 } });
            grandTotalInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "$" + Math.Round(grandTotal, 2, MidpointRounding.ToEven).ToString("0.##"), FontSize = 15 } });
            grandTotalInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, FontSize = 25 } });
            string paybtntext = !isFinishPayment ? "Pay" : "Finished Payment";
            Button payment = new Button() { Content = paybtntext };
            payment.Click += Pay_Click;
            payment.Background = new SolidColorBrush(Status == Ref_Order_Status.Ready ? Colors.AliceBlue : Colors.AntiqueWhite);
            payment.IsEnabled = grandTotal > 0 && !isFinishPayment && canProceedPayment;
            grandTotalInfo.Add(new GridInfo() { Component = payment });
            panel.Children.Add(Gen_Grid.RenderGrid(grandTotalInfo));


            border.Background = Status == Ref_Order_Status.FinishPayment ? new SolidColorBrush(Colors.Lavender) : (new Button()).Background;

            return border;
        }
    }
}
