using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Management;
using M3.SplitBill;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
    public class SplitBillSetupPanel : ManagementPanel
    {
        private OD_List rOrderedList;
        private Window rParent;
        private Grid fMainFrame;
        private StackPanel fOrderedPanel;
        private StackPanel fBillPanel;
        private Popup fPopupSplitBillPanel;
        private Billing fBills;

        public SplitBillSetupPanel(OD_List anOrderedList, Window aMain, RoutedEventHandler aDashboardHandler) : base(aMain, aDashboardHandler)
        {
            rOrderedList = anOrderedList;
            rParent = aMain;
            fMainFrame = new Grid();
            fOrderedPanel = new StackPanel();
            fBillPanel = new StackPanel();
            InitOrderItems();

            Init();
            BillingInfo billInfo = new BillingInfo()
            {
                OrderDetails = rOrderedList.CurrentOrderDetails,
                OrderType = rOrderedList.OrderType,
                Parent = fPopupSplitBillPanel,
                ItemsOrdered = fOrderItems,
                TipProcessor = rOrderedList.TipsProcessor
            };

            fBills = new Billing(billInfo);
        }

        private List<CHK_OrderedItem> fOrderItems;
        private void Init()
        {
            fPopupSplitBillPanel = new Popup();
            fPopupSplitBillPanel.Width = rParent.Width / 1.3;
            fPopupSplitBillPanel.Height = rParent.Height / 1.3;
            fPopupSplitBillPanel.VerticalOffset = 120;
            fPopupSplitBillPanel.HorizontalOffset = 150;
            fPopupSplitBillPanel.Placement = PlacementMode.RelativePoint;
        }

        private void InitOrderItems()
        {
            fOrderItems = new List<CHK_OrderedItem>();

            //rendering ordered items
            foreach (OrderedItem item in rOrderedList.OrderedItems.Values)
            {
                CHK_OrderedItem orItem = new CHK_OrderedItem(item);
                fOrderedPanel.Children.Add(orItem);
                fOrderItems.Add(orItem);
            }
        }

        public override void DoRender()
        {
            try
            {
                ManagementContentPanel.Children.Clear();
                ManagementContentPanel.Children.Add(fOrderedPanel);
                RenderBillPanel();
            }
            catch (Exception e)
            {
                ClosePanelWithLog(e);
            }
        }

        private void UpdateBillPanelAndOptions()
        {
            try
            {
                RenderBillPanel();
                RenderOptions();
            }
            catch (Exception e)
            {
                ClosePanelWithLog(e);
            }
        }

        private void RenderBillPanel()
        {
            //rendering bills
            ManagementDetails.Children.Clear();
            fBillPanel.Children.Clear();
            fBillPanel.Children.Clear();
            ManagementDetails.Children.Add(fBillPanel);
            fBillPanel.Children.Add(GenNumberOfBills());
            fBillPanel.Children.Add(Gen_Grid.GenEmptyRow(10));
            fBills.Render(ManagementDetails, UpdateBillPanelAndOptions);
        }


        private Grid GenNumberOfBills()
        {
            List<GridInfo> info = new List<GridInfo>();
            bool canChange = fBills.CanChange();

            Button dec = new Button() { Content = "-", FontSize = 30 };
            dec.Click += Dec_Click;
            dec.IsEnabled = canChange;
            dec.Background = new SolidColorBrush(Colors.FloralWhite);

            info.Add(new GridInfo() { Component = dec });
            info.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, FontSize = 30 }, Width = 0.2 });

            Button inc = new Button() { Content = "+", FontSize = 30 };
            inc.Click += Inc_Click;
            inc.IsEnabled = canChange;
            inc.Background = new SolidColorBrush(Colors.AliceBlue);
            info.Add(new GridInfo() { Component = inc });

            return Gen_Grid.RenderGrid(info);
        }

        //private void Rerender()
        //{
        //  Grid frame = base.Render();
        //  fPopupSplitBillPanel.Child = frame;

        //}

        public override Grid Render()
        {
            Grid frame = base.Render();

            rParent.IsEnabled = false;
            fPopupSplitBillPanel.Child = frame;
            fPopupSplitBillPanel.IsOpen = true;

            return frame;
        }

        private void Dec_Click(object sender, RoutedEventArgs e)
        {
            fBills.RemoveBill();

            RenderBillPanel();
        }

        private void Inc_Click(object sender, RoutedEventArgs e)
        {
            fBills.AddBill();
            RenderBillPanel();
        }

        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            rOrderedList.CurrentOrderDetails.STATUS.Value = (int)Ref_Order_Status.FinishPayment;
            using (DalHarness harness = new DalHarness())
            {
                harness.Update(rOrderedList.CurrentOrderDetails);
            }
            rParent.IsEnabled = true;
            fPopupSplitBillPanel.IsOpen = false;
            rOrderedList.ClearEntireOrderedItems();
        }

        private void ClosePanelWithLog(Exception e)
        {
            M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
            rParent.IsEnabled = true;
            fPopupSplitBillPanel.IsOpen = false;
        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            rParent.IsEnabled = true;
            fPopupSplitBillPanel.IsOpen = false;
        }


        protected override List<GridInfo> RenderOptionBar()
        {
            try
            {
                double amountChecked = fBills.CalculateTotalAmountNeedToPay();
                double paidAmount = 0;
                bool finishedPayments = fBills.Bills.Count > 0;
                foreach (BillInfo info in fBills.Bills.Values)
                {
                    finishedPayments = finishedPayments && info.Status == Dal.Entity.Ref_Order_Status.FinishPayment;
                    paidAmount += info.GrandTotal;
                    if (!finishedPayments)
                        break;

                }
                paidAmount = Math.Round(paidAmount, 2, MidpointRounding.ToEven);
                if (finishedPayments && amountChecked == paidAmount)
                {
                    Finish_Click(null, null);
                    return new List<GridInfo>();
                }

                List<GridInfo> opContents = new List<GridInfo>();

                //Button paymentBtn = new Button() { Content = "Finish" };
                //paymentBtn.Click += Finish_Click;
                //paymentBtn.IsEnabled = finishedPayments;
                //paymentBtn.Background = finishedPayments ? new SolidColorBrush(Colors.Aquamarine) : (new Button()).Background;

                Button canceltBtn = new Button() { Content = "Cancel" };
                canceltBtn.Click += Cancel_Click;

                //opContents.Add(new GridInfo() { Component = paymentBtn });
                opContents.Add(new GridInfo() { Component = canceltBtn });
                opContents.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });


                return opContents;
            }
            catch (Exception e)
            {
                ClosePanelWithLog(e);

                return new List<GridInfo>();
            }
        }
    }
}
