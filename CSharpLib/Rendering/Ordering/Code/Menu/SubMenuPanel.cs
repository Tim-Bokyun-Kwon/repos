using M3.Dal.Entity;
using M3.Ordering.StoreCredit;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
    public class SubMenuPanel
    {
        private List<DAL_EN_Sub_Menu> rAvaiableSubMenus;
        private HashSet<int> SelectedSubMenuLookup;
        private List<CHK_SubMenuItem> fSubMenus;
        private Popup rPopUp;
        private OrderedItem fOrderedItem;

        public SubMenuPanel(List<DAL_EN_Sub_Menu> anAvaiableSubmenus, List<DAL_EN_Sub_Menu> aSelectedSubmenus, Popup aPopUp, OrderedItem anOrderedItem)
        {
            rAvaiableSubMenus = anAvaiableSubmenus;
            SelectedSubMenuLookup = new HashSet<int>(aSelectedSubmenus.ConvertAll<int>(x => x.PKEY.Value));
            rPopUp = aPopUp;
            fOrderedItem = anOrderedItem;
            fSubMenus = new List<CHK_SubMenuItem>();
        }

        public void Render()
        {
            Grid result = new Grid();

            RowDefinition subMenuItems = new RowDefinition() { Height = new GridLength(90, GridUnitType.Star) };
            RowDefinition buttons = new RowDefinition() { Height = new GridLength(10, GridUnitType.Star) };
            result.RowDefinitions.Add(subMenuItems);
            result.RowDefinitions.Add(buttons);



            //result.Background = new SolidColorBrush(Colors.LightGray);

            Border border = new Border();
            border.Background = new SolidColorBrush(Colors.White);
            border.BorderThickness = new Thickness(1);
            border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            border.CornerRadius = new CornerRadius(5);

            ScrollViewer scView = new ScrollViewer();
            ListBox panel = new ListBox();
            foreach (DAL_EN_Sub_Menu subMenu in rAvaiableSubMenus)
            {
                CHK_SubMenuItem item = new CHK_SubMenuItem(subMenu);
                item.IsChecked = SelectedSubMenuLookup.Contains(subMenu.PKEY.Value);

                fSubMenus.Add(item);
                panel.Items.Add(item);
            }

            if (panel.Items.Count == 0)
            {
                TextBox notAvailable = new TextBox();
                notAvailable.Text = "No avaiable Add-On";
                notAvailable.FontSize = 20;
                notAvailable.Margin = new Thickness(0, 20, 0, 20);
                notAvailable.IsEnabled = false;
                notAvailable.BorderBrush = null;

                panel.Items.Add(notAvailable);
                panel.HorizontalAlignment = HorizontalAlignment.Center;
            }


            scView.Content = panel;

            border.Child = scView;


            Grid.SetRow(border, 0);
            Grid.SetColumn(border, 0);
            result.Children.Add(border);
            //optionFrame.Children.Add(border);



            Button CancelBtn = new Button() { FontSize = 20 };
            CancelBtn.Content = "Cancel";
            CancelBtn.Style = Application.Current.Resources["MenuItemRoundButton"] as Style;
            CancelBtn.Margin = new Thickness(5);
            CancelBtn.Background = new SolidColorBrush(Colors.LightCoral);
            CancelBtn.Click += Cancel_Click;

            Button ClearBtn = new Button() { FontSize = 20 };
            ClearBtn.Content = "Clear";
            ClearBtn.Style = Application.Current.Resources["MenuItemRoundButton"] as Style;
            ClearBtn.Margin = new Thickness(5);
            ClearBtn.Background = new SolidColorBrush(Colors.LightPink);
            ClearBtn.Click += Clear_Click;

            Button okBtn = new Button() { FontSize = 20 };
            okBtn.Content = "OK";
            okBtn.Style = Application.Current.Resources["MenuItemRoundButton"] as Style;
            okBtn.Margin = new Thickness(5);
            okBtn.Background = new SolidColorBrush(Colors.LightCyan);
            okBtn.Click += Ok_Click;

            GridInfo cancelInfo = new GridInfo() { Component = CancelBtn };
            GridInfo clearInfo = new GridInfo() { Component = ClearBtn };
            GridInfo okInfo = new GridInfo() { Component = okBtn };


            Grid pnlBtns = Gen_Grid.RenderGrid(new List<GridInfo>() { cancelInfo, clearInfo, okInfo });
            pnlBtns.Background = new SolidColorBrush(Colors.LightGray);


            Grid.SetRow(pnlBtns, 1);
            Grid.SetColumn(pnlBtns, 0);
            result.Children.Add(pnlBtns);

            rPopUp.Child = result;


            rPopUp.IsOpen = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            fOrderedItem.ActivateMain();
            rPopUp.IsOpen = false;
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            foreach (CHK_SubMenuItem subm in fSubMenus)
            {
                subm.IsChecked = false;
            }
        }

        private bool Validate(List<CHK_SubMenuItem> selected)
        {
            if (StoreCreditManager.IsStoreCreditCategory(fOrderedItem.Menu.ID_CAT.Value))
            {
                return selected.Count == 1;
            }

            return true;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            List<CHK_SubMenuItem> selected = fSubMenus.FindAll(x => x.IsChecked.Value);
            bool isValid = Validate(selected);
            if (isValid)
            {
                fOrderedItem.UpdateSubMenus(selected);

                fOrderedItem.ActivateMain();
                rPopUp.IsOpen = false;
                return;
            }

            Button okBtn = sender as Button;
            okBtn.Background = new SolidColorBrush(Colors.Red);
        }
    }
}
