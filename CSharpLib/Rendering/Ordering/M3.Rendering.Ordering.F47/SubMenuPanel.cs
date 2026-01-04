using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

      ColumnDefinition addOnCol = new ColumnDefinition();
      addOnCol.Width = new GridLength(4, GridUnitType.Star);
      result.ColumnDefinitions.Add(addOnCol);


      DockPanel optionFrame = new DockPanel();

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

      border.Child = result;
      DockPanel.SetDock(scView, Dock.Top);
      optionFrame.Children.Add(scView);


      Grid.SetRow(optionFrame, 0);
      Grid.SetColumn(optionFrame, 0);
      result.Children.Add(optionFrame);
      //optionFrame.Children.Add(border);

      rPopUp.Child = border;

      Grid pnlBtns = new Grid();

      ColumnDefinition CancelCol = new ColumnDefinition();
      CancelCol.Width = new GridLength(1, GridUnitType.Star);

      ColumnDefinition ClearCol = new ColumnDefinition();
      ClearCol.Width = new GridLength(1, GridUnitType.Star);

      ColumnDefinition okCol = new ColumnDefinition();
      okCol.Width = new GridLength(1, GridUnitType.Star);

      pnlBtns.ColumnDefinitions.Add(CancelCol);
      pnlBtns.ColumnDefinitions.Add(ClearCol);
      pnlBtns.ColumnDefinitions.Add(okCol);

      RowDefinition gridRow1 = new RowDefinition();
      gridRow1.Height = new GridLength(45);

      pnlBtns.RowDefinitions.Add(gridRow1);

      Button CancelBtn = new Button();
      CancelBtn.Content = "Cancel";
      CancelBtn.Click += Cancel_Click;
      Grid.SetRow(CancelBtn, 0);
      Grid.SetColumn(CancelBtn, 0);
      pnlBtns.Children.Add(CancelBtn);

      Button ClearBtn = new Button();
      ClearBtn.Content = "Clear";
      ClearBtn.Click += Clear_Click;
      Grid.SetRow(ClearBtn, 0);
      Grid.SetColumn(ClearBtn, 1);
      pnlBtns.Children.Add(ClearBtn);

      Button okBtn = new Button();
      okBtn.Content = "OK";
      okBtn.Click += Ok_Click;
      Grid.SetRow(okBtn, 0);
      Grid.SetColumn(okBtn, 2);

      pnlBtns.Children.Add(okBtn);

      Border Btnborder = new Border();
      Btnborder.Background = new SolidColorBrush(Colors.White);
      Btnborder.BorderThickness = new Thickness(1);
      Btnborder.BorderBrush = new SolidColorBrush(Colors.SlateGray);
      Btnborder.CornerRadius = new CornerRadius(5);
      Btnborder.Child = pnlBtns;

      DockPanel.SetDock(Btnborder, Dock.Bottom);
      optionFrame.Children.Add(Btnborder);
      TextBlock fSum = new TextBlock();
      DockPanel.SetDock(fSum, Dock.Bottom);
      optionFrame.Children.Add(fSum);

      rPopUp.IsOpen = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
      fOrderedItem.ActivateMain();
      rPopUp.IsOpen = false;
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
      foreach(CHK_SubMenuItem subm in fSubMenus)
      {
        subm.IsChecked = false;
      }
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
      List<CHK_SubMenuItem> selected = fSubMenus.FindAll(x => x.IsChecked.Value);
      fOrderedItem.UpdateSubMenus(selected);

      fOrderedItem.ActivateMain();
      rPopUp.IsOpen = false;
    }
  }
}
