using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace M3.Management
{
    public abstract class ManagementPanel
    {
        private Window fMain;
        protected Grid ManagementFrame;
        protected Grid ManagementContentPanel;
        protected StackPanel ManagementDetails;
        private Grid Options;
        protected RoutedEventHandler rDashboardHandler;

        public ManagementPanel(Window aMain, RoutedEventHandler aDashboardHandler)
        {
            fMain = aMain;
            rDashboardHandler = aDashboardHandler;
            Initialize();
        }

        private void Initialize()
        {
            List<GridInfo> grInfos = new List<GridInfo>();

            ManagementContentPanel = new Grid();

            ScrollViewer summaryScroll = new ScrollViewer();
            Border summaryBorder = Gen_Border.RenderBorder();
            summaryScroll.Content = ManagementContentPanel;
            summaryBorder.Child = summaryScroll;
            GridInfo summaryInfo = new GridInfo()
            {
                Component = summaryBorder,
                RowIdx = 0,
                Width = 1
            };
            grInfos.Add(summaryInfo);
            ScrollViewer detailScroll = new ScrollViewer();
            ManagementDetails = new StackPanel();
            detailScroll.Content = ManagementDetails;
            Border detailesBorder = Gen_Border.RenderBorder();
            detailesBorder.Child = detailScroll;
            GridInfo detailsInfo = new GridInfo()
            {
                Component = detailesBorder,
                RowIdx = 0,
                Width = 1
            };
            grInfos.Add(detailsInfo);

            ManagementFrame = Gen_Grid.RenderGrid(grInfos);

            List<GridInfo> optionInfos = new List<GridInfo>();
            Options = new Grid();
            Grid.SetRow(Options, 1);
            Grid.SetColumn(Options, 0);


            RowDefinition row = new RowDefinition();
            row.Height = new GridLength(95, GridUnitType.Star);
            ManagementFrame.RowDefinitions.Add(row);

            RowDefinition row1 = new RowDefinition();
            row1.Height = new GridLength(5, GridUnitType.Star);
            ManagementFrame.RowDefinitions.Add(row1);
            ManagementFrame.Children.Add(Options);
        }



        protected virtual List<GridInfo> RenderOptionBar()
        {
            List<GridInfo> optionsInfo = new List<GridInfo>();
            Button mainWindowBtn = new Button();
            mainWindowBtn.Content = "Main Window";
            mainWindowBtn.Click += rDashboardHandler;

            Button cashDrawer = new Button() { Content = "Cash Drawer" };
            cashDrawer.Click += CashDrawer_Click;

            optionsInfo.Add(new GridInfo() { Component = mainWindowBtn });
            optionsInfo.Add(new GridInfo() { Component = cashDrawer });
            optionsInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, HorizontalAlignment = HorizontalAlignment.Left, FontSize = 20 } });

            return optionsInfo;
        }

        protected virtual void RenderOptions()
        {
            List<GridInfo> opContents = RenderOptionBar();
            Grid optionRow = Gen_Grid.RenderGrid(opContents);
            Options.Children.Add(optionRow);
        }


        private void CashDrawer_Click(object aSender, RoutedEventArgs e)
        {
            Printing.Receipt.CashDrawer_Management.OpenCashDrawer();
        }

        public abstract void DoRender();

        public virtual Grid Render()
        {
            DoRender();
            RenderOptions();

            return ManagementFrame;
        }
    }
}
