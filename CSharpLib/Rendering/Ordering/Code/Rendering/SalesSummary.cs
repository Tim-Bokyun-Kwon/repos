using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using M3.Printing.Receipt;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static M3.Printing.Receipt.Print_SalesSummary;

namespace M3.Rendering.Ordering
{
    public class SalesSummary
    {
        private Grid SalesSummaryFrame;
        private StackPanel summary;
        private ScrollViewer fContentScrol;
        private StackPanel SummaryDetails;
        private Grid Options;
        private DateTime fTargetDate = DateTime.Today;
        private Dictionary<int, DAL_EN_Menu> fMenuLookup;
        private Window fMain;
        private ComboBox fDateOptions;

        private int fCode;
        private string m_subCode;
        private bool InExC;
        private double moduler;
        private Ref_Order_Type fCurrentOrderType;

        public SalesSummary(Window aMain, string aCode, Ref_Order_Type aCurrentOrderType)
        {
            fMain = aMain;
            fCurrentOrderType = aCurrentOrderType;
            string[] codes = aCode.Split(',');
            if (!string.IsNullOrEmpty(aCode) && codes.Length > 1 && int.TryParse(codes[1], out fCode))
            {
                InExC = codes[1].Length > 2;
            }

            if (!string.IsNullOrEmpty(aCode) && aCode.Length > 2)
            {
                m_subCode = aCode.Substring(2);
            }
            Initialize();
            InitMenu();
        }

        private void InitMenu()
        {
            fMenuLookup = new Dictionary<int, DAL_EN_Menu>();
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> menus = harness.ReadEntities(new DAL_EN_Menu());
                foreach (DalEntity menuEn in menus)
                {
                    DAL_EN_Menu menu = menuEn as DAL_EN_Menu;
                    fMenuLookup[menu.Key] = menu;
                }
            }
        }

        private void Initialize()
        {
            List<GridInfo> grInfos = new List<GridInfo>();

            ScrollViewer summaryScroll = new ScrollViewer();
            summary = new StackPanel();

            Border summaryBorder = Gen_Border.RenderBorder();
            summaryBorder.Child = summary;
            summaryScroll.Content = summaryBorder;
            GridInfo summaryInfo = new GridInfo()
            {
                Component = summaryScroll,
                RowIdx = 0,
                Width = 1
            };
            grInfos.Add(summaryInfo);

            fContentScrol = new ScrollViewer();
            SummaryDetails = new StackPanel();
            fContentScrol.Content = SummaryDetails;
            Border detailesBorder = Gen_Border.RenderBorder();
            detailesBorder.Child = fContentScrol;
            GridInfo detailsInfo = new GridInfo()
            {
                Component = detailesBorder,
                RowIdx = 0,
                Width = 1
            };
            grInfos.Add(detailsInfo);

            SalesSummaryFrame = Gen_Grid.RenderGrid(grInfos);

            List<GridInfo> optionInfos = new List<GridInfo>();
            Options = new Grid();
            Grid.SetRow(Options, 1);
            Grid.SetColumn(Options, 0);


            RowDefinition row = new RowDefinition();
            row.Height = new GridLength(95, GridUnitType.Star);
            SalesSummaryFrame.RowDefinitions.Add(row);

            RowDefinition row1 = new RowDefinition();
            row1.Height = new GridLength(5, GridUnitType.Star);
            SalesSummaryFrame.RowDefinitions.Add(row1);
            SalesSummaryFrame.Children.Add(Options);
        }

        private void RenderDateOptions()
        {
            if (fDateOptions == null)
            {
                fDateOptions = new ComboBox();
                fDateOptions.ItemsSource = new List<string>() { BLP_SalesSummary.OPTION_DAILY, BLP_SalesSummary.OPTION_MONTHLY, BLP_SalesSummary.OPTION_QUATERLY };
                fDateOptions.SelectedItem = BLP_SalesSummary.OPTION_DAILY;
                fDateOptions.SelectionChanged += DateOption_Changed;
                fDateOptions.FontSize = 15;
            }
            else
            {
                ComboBox temp = new ComboBox();
                temp.ItemsSource = new List<string>() { BLP_SalesSummary.OPTION_DAILY, BLP_SalesSummary.OPTION_MONTHLY, BLP_SalesSummary.OPTION_QUATERLY };
                temp.SelectedItem = fDateOptions.SelectedItem;
                temp.SelectionChanged += DateOption_Changed;
                temp.FontSize = 15;
                fDateOptions = temp;
            }
            //options.HorizontalAlignment = HorizontalAlignment.Left;

            List<GridInfo> optionInfo = new List<GridInfo>();
            optionInfo.Add(new GridInfo() { Component = new TextBox() { Text = "", FontSize = 20, Opacity = 0 }, Width = 0.001 });
            optionInfo.Add(new GridInfo() { Component = fDateOptions });
            optionInfo.Add(new GridInfo() { Component = new TextBox() { Text = "", FontSize = 20, Opacity = 0 }, Width = 0.001 });

            summary.Children.Add(Gen_Grid.RenderGrid(optionInfo));
        }

        private void RenderDateNav()
        {
            List<GridInfo> DateNavigation = new List<GridInfo>();

            Button prevBtn = new Button();
            prevBtn.Content = "<";
            prevBtn.FontSize = 20;
            prevBtn.Click += Nav_Click;

            GridInfo prev = new GridInfo()
            {
                Component = prevBtn,
                Width = 4
            };
            DateNavigation.Add(prev);

            DateNavigation.Add(new GridInfo() { Component = new TextBlock() });

            TextBlock targetDate = new TextBlock();
            targetDate.Text = BLP_SalesSummary.GetOptionText(fDateOptions.SelectedItem.ToString(), fTargetDate);
            targetDate.FontSize = 20;
            targetDate.IsEnabled = false;
            targetDate.HorizontalAlignment = HorizontalAlignment.Center;
            GridInfo dateInfo = new GridInfo()
            {
                Component = targetDate,
                Width = 8
            };
            DateNavigation.Add(dateInfo);
            DateNavigation.Add(new GridInfo() { Component = new TextBlock() });

            Button nextBtn = new Button();
            nextBtn.Content = ">";
            nextBtn.FontSize = 20;
            nextBtn.Click += Nav_Click;

            GridInfo next = new GridInfo()
            {
                Component = nextBtn,
                Width = 4
            };
            DateNavigation.Add(next);

            Grid dateNavGrid = Gen_Grid.RenderGrid(DateNavigation);

            summary.Children.Add(dateNavGrid);
        }


        private SalesSummaryPrintInfo fCurrentPrintInfo;
        public List<DAL_EN_OrderDetails> fOrdersForSaveFile;
        public Dictionary<int, List<DAL_EN_Payment>> paymentsLookup;
        public Dictionary<int, List<DAL_EN_Transaction_Fee>> transactionsLookup;

        private void RenderSalesSummary()
        {
            BLP_SalesSummary bLP_SalesSummary = new BLP_SalesSummary(fTargetDate, m_subCode, fDateOptions.SelectedItem.ToString(), moduler, fCode, InExC);
            SalesSummaryInfo salesSummaryInfo = bLP_SalesSummary.GenerateSalesSummary();
            fOrdersForSaveFile = salesSummaryInfo.OrdersForSaveFile;
            paymentsLookup = salesSummaryInfo.PaymentsLookup;
            transactionsLookup = salesSummaryInfo.TransactionsLookup;
            summary.Children.Add(Gen_Grid.GenEmptyRow(15));

            Button saveCredit = new Button() { Content = "Save File", FontSize = 20 };
            saveCredit.Click += SaveFile_Click;
            GridInfo saveInfo = new GridInfo() { Component = saveCredit };
            Button selectFile = new Button() { Content = "Select File", FontSize = 20 };
            selectFile.Click += SelectFile_Click;
            GridInfo selectFileGrid = new GridInfo() { Component = selectFile };
            Button detailsBTN = new Button() { Content = "Show Card Terminal Transactions", FontSize = 20 };
            detailsBTN.Click += Details_Click;
            GridInfo transaction = new GridInfo() { Component = detailsBTN, Width = 1.5 };
            Button summaryPrint = new Button() { Content = "Print", Background = new SolidColorBrush(Colors.Aquamarine) };
            summaryPrint.Click += SummaryPrint_Click;
            GridInfo printBtn = new GridInfo() { Component = summaryPrint };
            summary.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { printBtn, saveInfo, selectFileGrid, transaction }));


            summary.Children.Add(Gen_Grid.GenEmptyRow(15));
            //total sales
            List<GridInfo> salesInfo = new List<GridInfo>();
            salesInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Total:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
            salesInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", salesSummaryInfo.SalesTotal), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

            Grid totalRow = Gen_Grid.RenderGrid(salesInfo);
            summary.Children.Add(totalRow);

            //for hst
            salesSummaryInfo.HSTTotal = Math.Round(salesSummaryInfo.SalesTotal * Processor_Transaction_Fees.TaxRate, 2, MidpointRounding.ToEven);
            List<GridInfo> hstInfo = new List<GridInfo>();
            hstInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "HST:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
            hstInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", salesSummaryInfo.HSTTotal), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

            Grid hstRow = Gen_Grid.RenderGrid(hstInfo);
            summary.Children.Add(hstRow);
            summary.Children.Add(Gen_Grid.GenEmptyRow(15));

            List<GridInfo> cashInfo = new List<GridInfo>();
            double cashTax = Math.Round(salesSummaryInfo.CashTotal * Processor_Transaction_Fees.TaxRate, 2, MidpointRounding.ToEven);
            cashInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Cash Sales:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
            cashInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", salesSummaryInfo.CashTotal), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
            cashInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Tax:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
            cashInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", cashTax), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
            summary.Children.Add(Gen_Grid.RenderGrid(cashInfo));
            summary.Children.Add(Gen_Grid.GenEmptyRow(15));


            List<GridInfo> deliverySalesInfo = new List<GridInfo>();
            deliverySalesInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Delivery Sales Summary", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

            summary.Children.Add(Gen_Grid.RenderGrid(deliverySalesInfo));

            foreach (string typeName in DeliveryManager.GetAllKeys())
            {
                double sales = salesSummaryInfo.DeliverySalesLookup[typeName];
                List<GridInfo> deliveryInfo = new List<GridInfo>();
                deliveryInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("{0} Sales:", typeName), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
                deliveryInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", sales), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

                Grid deliveryRow = Gen_Grid.RenderGrid(deliveryInfo);
                summary.Children.Add(deliveryRow);
            }

            summary.Children.Add(Gen_Grid.GenEmptyRow(20));

            //transaction fee
            List<GridInfo> transactionInfo = new List<GridInfo>();
            transactionInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Transaction Fees", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

            Grid transRow = Gen_Grid.RenderGrid(transactionInfo);
            summary.Children.Add(transRow);


            //credit card
            List<GridInfo> creditInfo = new List<GridInfo>();
            creditInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Credit/Debit Card Fee(including Tax):", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 }, Width = 2 });
            creditInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", salesSummaryInfo.CrediFee), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

            Grid creditRow = Gen_Grid.RenderGrid(creditInfo);
            summary.Children.Add(creditRow);

            foreach (string typeName in DeliveryManager.GetAllKeys())
            {
                double delfee = salesSummaryInfo.DeliveryFeeLookup[typeName];
                List<GridInfo> deliveryInfo = new List<GridInfo>();
                deliveryInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("{0} Fee:", typeName), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
                deliveryInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", delfee), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
                deliveryInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Tax:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
                deliveryInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", delfee * Processor_Transaction_Fees.TaxRate), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

                Grid deliveryRow = Gen_Grid.RenderGrid(deliveryInfo);
                summary.Children.Add(deliveryRow);
            }

            summary.Children.Add(Gen_Grid.GenEmptyRow(15));
            //Tips

            if (fDateOptions.SelectedItem.ToString() == BLP_SalesSummary.OPTION_DAILY)
            {
                List<GridInfo> tipBeforeInfo = new List<GridInfo>();
                tipBeforeInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Tips Before 3:00pm:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
                tipBeforeInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", salesSummaryInfo.TipB), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

                Grid tipBRow = Gen_Grid.RenderGrid(tipBeforeInfo);
                summary.Children.Add(tipBRow);

                List<GridInfo> tipAfterInfo = new List<GridInfo>();
                tipAfterInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Tips After 3:00pm:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
                tipAfterInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", salesSummaryInfo.TipA), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

                Grid tipARow = Gen_Grid.RenderGrid(tipAfterInfo);
                summary.Children.Add(tipARow);
            }
            else
            {
                List<GridInfo> tipInfo = new List<GridInfo>();
                tipInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Tips:", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });
                tipInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("${0:N2}", salesSummaryInfo.TipA + salesSummaryInfo.TipB), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

                Grid tipARow = Gen_Grid.RenderGrid(tipInfo);
                summary.Children.Add(tipARow);
            }

            summary.Children.Add(Gen_Grid.GenEmptyRow(15));

            //menu summary
            salesSummaryInfo.AllItems.Sort((T1, T2) => T1.ID_MENU.Value.CompareTo(T2.ID_MENU.Value));
            Dictionary<string, int> itemCountLookup = new Dictionary<string, int>();
            int indexRow = 0;

            Dictionary<int, List<Grid>> items = new Dictionary<int, List<Grid>>();
            foreach (DAL_EN_Order_Item item in salesSummaryInfo.AllItems)
            {
                DAL_EN_Menu menuItem = null;
                if (fMenuLookup.TryGetValue(item.ID_MENU.Value, out menuItem))
                {
                    if (!itemCountLookup.ContainsKey(menuItem.NAME.Value))
                    {
                        itemCountLookup[menuItem.NAME.Value] = 0;
                    }
                    itemCountLookup[menuItem.NAME.Value] += item.QUANTITY.Value;
                }
            }

            foreach (DAL_EN_Menu menu in fMenuLookup.Values)
            {
                GenMenuCount(menu.NAME.Value, itemCountLookup.ContainsKey(menu.NAME.Value) ? itemCountLookup[menu.NAME.Value] : 0, menu.ID_CAT.Value, items);
            }


            foreach (List<Grid> menuGrids in items.Values)
            {
                foreach (Grid grid in menuGrids)
                {
                    if (indexRow % 2 > 0)
                    {
                        grid.Background = new SolidColorBrush(Colors.WhiteSmoke);
                    }
                    indexRow++;
                    summary.Children.Add(grid);
                }
                indexRow = 0;
                summary.Children.Add(Gen_Grid.GenEmptyRow(15));
            }

            fCurrentPrintInfo = new SalesSummaryPrintInfo();
            fCurrentPrintInfo.SalesTotal = Math.Round(salesSummaryInfo.SalesTotal, 2, MidpointRounding.ToEven);
            fCurrentPrintInfo.Tax = salesSummaryInfo.HSTTotal;
            fCurrentPrintInfo.Start = fTargetDate;
            fCurrentPrintInfo.End = fDateOptions.SelectedItem.ToString() == BLP_SalesSummary.OPTION_DAILY ? fTargetDate : fTargetDate.AddMonths(1).AddDays(-1);
            fCurrentPrintInfo.Delivery = new List<DeliveryPrintInfo>();
            double delSum = 0;
            foreach (KeyValuePair<string, double> del in salesSummaryInfo.DeliverySalesLookup)
            {
                fCurrentPrintInfo.Delivery.Add(new DeliveryPrintInfo()
                {
                    SelectedDelivery = DeliveryManager.GetDelivery(del.Key),
                    Sales = Math.Round(del.Value, 2, MidpointRounding.ToEven),
                    TransactionFee = salesSummaryInfo.DeliveryFeeLookup[del.Key],
                    TransactionTax = Math.Round(salesSummaryInfo.DeliveryFeeLookup[del.Key] * Processor_Transaction_Fees.TaxRate, 2, MidpointRounding.ToEven)
                });
                delSum += del.Value;
            }
            fCurrentPrintInfo.SalesItems = itemCountLookup;
            fCurrentPrintInfo.CreditCardTransactionFee = Math.Round(salesSummaryInfo.CrediFee, 2, MidpointRounding.ToEven);
            fCurrentPrintInfo.InStoreSales = salesSummaryInfo.SalesTotal - delSum;
        }


        private void GenMenuCount(string aMenuName, int aCount, int aCategory, Dictionary<int, List<Grid>> ItemLookup)
        {
            List<GridInfo> menuInfo = new List<GridInfo>();
            menuInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("{0}:", aMenuName), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 15 } });
            menuInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("{0}", aCount), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 15 } });

            Grid menuRow = Gen_Grid.RenderGrid(menuInfo);
            if (!ItemLookup.ContainsKey(aCategory))
            {
                ItemLookup[aCategory] = new List<Grid>();
            }
            //summary.Children.Add(menuRow);
            ItemLookup[aCategory].Add(menuRow);
        }

        private void RenderOptionBar()
        {
            List<GridInfo> menuInfo = new List<GridInfo>();
            Button mainWindowBtn = new Button();
            mainWindowBtn.Content = "Main Window";
            mainWindowBtn.Click += Dashborad_Click;

            Button cashDrawer = new Button() { Content = "Cash Drawer" };
            cashDrawer.Click += CashDrawer_Click;

            menuInfo.Add(new GridInfo() { Component = mainWindowBtn });
            menuInfo.Add(new GridInfo() { Component = cashDrawer });
            menuInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

            Grid optionRow = Gen_Grid.RenderGrid(menuInfo);
            Options.Children.Add(optionRow);
        }


        private void CashDrawer_Click(object aSender, RoutedEventArgs e)
        {
            Printing.Receipt.CashDrawer_Management.OpenCashDrawer();
        }


        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            SalesInfo info = new SalesInfo()
            {
                OrderDetails = fOrdersForSaveFile,
                PaymentLookup = paymentsLookup,
                FeeLookup = transactionsLookup,
                Start = fTargetDate,
                End = BLP_SalesSummary.GetEndDate(fDateOptions.SelectedItem.ToString(), fTargetDate)
            };

            BLP_SaveSalesFile blProcess = new BLP_SaveSalesFile(info);
            blProcess.WriteSalesFile();
        }

        private void SelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Select a CSV file",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Multiselect = false
            };

            if (dialog.ShowDialog() == true)
            {
                string filePath = dialog.FileName;
                //MessageBox.Show($"Selected file:\n{filePath}");
                //string extension = System.IO.Path.GetExtension(filePath);
                //string fileName = System.IO.Path.GetFileNameWithoutExtension(filePath) + "_Copy" + extension;
                //string path = System.IO.Path.GetDirectoryName(filePath);

                //string newFile = Path.Combine(path, fileName);
                //using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                //{
                //    fs.reali
                //}
                //using (StreamWriter streamWriter = new StreamWriter(newFile))
                //{
                //    foreach (var line in File.ReadLines(filePath))
                //    {
                //        string lineText = line.Trim();
                //    }
                //}
                BLP_CloneCsvFile bLP_CloneCsvFile = new BLP_CloneCsvFile(filePath, fTargetDate, fDateOptions.SelectedItem.ToString());
                bLP_CloneCsvFile.Save();
            }
        }


        private void Details_Click(object sender, RoutedEventArgs e)
        {
            CreditCardTransaction terminalTranaction = new CreditCardTransaction(SummaryDetails);
            terminalTranaction.RenderTransactions(fTargetDate, fTargetDate.AddDays(1).AddMinutes(-1));
        }

        private void SummaryPrint_Click(object sender, RoutedEventArgs e)
        {
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> printers = harness.ReadEntities(new DAL_EN_Ref_Printer());
                Process_Printing pr = new Process_Printing();
                pr.PrintSalesSummary(printers, fCurrentPrintInfo);
            }
        }


        private void Dashborad_Click(object sender, RoutedEventArgs e)
        {
            Dashboard dsh = new Dashboard(fMain);
            dsh.CurrentOrderType = fCurrentOrderType;
            fMain.Content = dsh.Render();
        }

        public Grid RenderSummary()
        {
            RenderDateOptions();
            RenderDateNav();
            RenderSalesSummary();
            RenderOptionBar();

            return SalesSummaryFrame;
        }

        private void DoRender()
        {
            summary.Children.Clear();
            RenderDateOptions();
            RenderDateNav();
            RenderSalesSummary();
        }

        private void DateOption_Changed(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb != null && cmb.SelectedItem != null)
            {
                string select = cmb.SelectedItem.ToString();
                if (select == BLP_SalesSummary.OPTION_DAILY)
                {
                    fTargetDate = DateTime.Today;
                }
                else if (select == BLP_SalesSummary.OPTION_MONTHLY)
                {
                    fTargetDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                }
                else
                {
                    //Quaterly
                    int quater = BLP_SalesSummary.GetQuater(DateTime.Today.Month);
                    fTargetDate = BLP_SalesSummary.GetStartDateOfQuater(quater);
                }
            }
            DoRender();
        }

        private void Nav_Click(object aSender, RoutedEventArgs e)
        {
            Button btn = aSender as Button;
            if (btn.Content.ToString() == "<")
            {
                switch (fDateOptions.SelectedItem.ToString())
                {
                    case BLP_SalesSummary.OPTION_DAILY:
                        fTargetDate = fTargetDate.AddDays(-1);
                        break;
                    case BLP_SalesSummary.OPTION_MONTHLY:
                        fTargetDate = fTargetDate.AddMonths(-1);
                        break;
                    default:
                        fTargetDate = fTargetDate.AddMonths(-3);
                        break;
                }
            }
            else
            {
                switch (fDateOptions.SelectedItem.ToString())
                {
                    case BLP_SalesSummary.OPTION_DAILY:
                        fTargetDate = fTargetDate.AddDays(1);
                        break;
                    case BLP_SalesSummary.OPTION_MONTHLY:
                        fTargetDate = fTargetDate.AddMonths(1);
                        break;
                    default:
                        fTargetDate = fTargetDate.AddMonths(3);
                        break;
                }
            }

            DoRender();
        }
    }
}
