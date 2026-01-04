using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.StoreCredit;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
    public class BTN_MenuItem : Button
    {
        private DAL_EN_Menu rMenu;
        private OD_List rOrderedItemFrame;

        public BTN_MenuItem(DAL_EN_Menu aMenuItem, OD_List anOrderedItemFrame)
        {
            rMenu = aMenuItem;

            Style = Application.Current.Resources["MenuItemRoundButton"] as Style;
            Height = 130;
            StackPanel btnContent = new StackPanel();
            btnContent.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { new GridInfo() { Component = new TextBlock() { Text = aMenuItem.NAME.Value, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(5), Foreground = new SolidColorBrush(Colors.Black) } } }));
            btnContent.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { new GridInfo() { Component = new TextBlock() { Text = "CAD $" + aMenuItem.PRICE.Value, HorizontalAlignment = HorizontalAlignment.Center, Foreground = new SolidColorBrush(Colors.Black) } } }));

            Content = btnContent;
            rOrderedItemFrame = anOrderedItemFrame;
            Margin = new Thickness(5);
            FontSize = 15;
            Background = new SolidColorBrush(Colors.AliceBlue);

            this.Click += AddOrderList;
        }

        public void AddOrderList(DAL_EN_Menu aMenu)
        {
            OrderedItem oItem;
            string itemKey = OrderedItem.GetOrderedItemId(aMenu, null, null);
            if (rOrderedItemFrame.OrderedItems.ContainsKey(itemKey))
            {
                oItem = rOrderedItemFrame.OrderedItems[itemKey];
                oItem.Count++;
                oItem.Update();
            }
            else
            {
                oItem = new OrderedItem(rOrderedItemFrame, rMenu);
                rOrderedItemFrame.OrderedItems[itemKey] = oItem;
                oItem.Render();
                DockPanel.SetDock(oItem.OrderItemFrame, Dock.Top);
                rOrderedItemFrame.fOrderedListPanel.Children.Add(oItem.OrderItemFrame);
            }
            rOrderedItemFrame.CalcTotal();
            if (StoreCreditManager.IsStoreCreditCategory(aMenu.ID_CAT.Value))
            {
                MenuItemBuilder.ClearMenuItemsCached();
                rOrderedItemFrame.MenuInit?.Invoke(rOrderedItemFrame.CurrentOrderDetails);
            }
        }

        public void AddOrderList(object sender, RoutedEventArgs e)
        {
            AddOrderList(rMenu);
        }
    }
}
