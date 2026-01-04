using M3.Management;
using M3.Rendering.Ordering;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Settings
{
    public class SettingsManagement : ManagementPanel
  {
    public SettingsManagement(Window aMain, RoutedEventHandler aDashboardHandler) : base(aMain, aDashboardHandler)
    {
    }


    public override void DoRender()
    {
      ManagementContentPanel.Children.Clear();
      List<GridInfo> DateNavigation = new List<GridInfo>();

      Button EmployeeCreate = new Button();
      EmployeeCreate.Content = "Employee";
      EmployeeCreate.FontSize = 20;
      EmployeeCreate.Click += Employee_Click;

      GridInfo emInfo = new GridInfo()
      {
        Component = EmployeeCreate,
        Width = 1
      };
      DateNavigation.Add(emInfo);

      Button workHours = new Button();
      workHours.Content = "Work Hours";
      workHours.FontSize = 20;
      workHours.Click += WorkHours_Click;

      GridInfo workHoursInfo = new GridInfo()
      {
        Component = workHours,
        Width = 1
      };
      DateNavigation.Add(workHoursInfo);

      Button menuSetting = new Button();
      menuSetting.Content = "Menu";
      menuSetting.FontSize = 20;
      menuSetting.Click += Menu_Click;

      GridInfo menuInfo = new GridInfo()
      {
        Component = menuSetting,
        Width = 1
      };
      DateNavigation.Add(menuInfo);

      Button discountSetting = new Button() { Content = "Discount", FontSize = 20 };
      discountSetting.Click += Discount_Click;
      DateNavigation.Add(new GridInfo() { Component = discountSetting });

      Grid dateNavGrid = Gen_Grid.RenderGrid(DateNavigation);

      ManagementContentPanel.Children.Add(dateNavGrid);

      RowDefinition row1 = new RowDefinition();
      row1.Height = new GridLength(5, GridUnitType.Star);
      ManagementContentPanel.RowDefinitions.Add(row1);

      RowDefinition pnlRow = new RowDefinition();
      pnlRow.Height = new GridLength(95, GridUnitType.Star);
      ManagementContentPanel.RowDefinitions.Add(pnlRow);
    }

    private void CleanExistingPanel()
    {
      if (ManagementContentPanel.Children.Count == 2)
      {
        ManagementContentPanel.Children.RemoveAt(1);
      }
    }


    private void WorkHours_Click(object aSender, RoutedEventArgs e)
    {
      CleanExistingPanel();
      Border whBorder = Gen_Border.RenderBorder();
      WorkHoursSetting whSetting = new WorkHoursSetting(ManagementDetails);
      whBorder.Child = whSetting.Rendering();

      Grid.SetRow(whBorder, 1);
      ManagementContentPanel.Children.Add(whBorder);
    }


    private void Employee_Click(object aSender, RoutedEventArgs e)
    {
      CleanExistingPanel();
      Border emBorder = Gen_Border.RenderBorder();
      EmployeeSettings emSetting = new EmployeeSettings();
      emBorder.Child = emSetting.Rendering();

      Grid.SetRow(emBorder, 1);
      ManagementContentPanel.Children.Add(emBorder);
    }

    private void Menu_Click(object aSender, RoutedEventArgs e)
    {
      CleanExistingPanel();
      Border emBorder = Gen_Border.RenderBorder();
      MenuSettings emSetting = new MenuSettings(ManagementDetails, ManagementContentPanel);
      emBorder.Child = emSetting.Rendering();

      Grid.SetRow(emBorder, 1);
      ManagementContentPanel.Children.Add(emBorder);
    }

    private void Discount_Click(object aSender, RoutedEventArgs e)
    {
      CleanExistingPanel();
      Border emBorder = Gen_Border.RenderBorder();
      DiscountSettings disSetting = new DiscountSettings(ManagementDetails);
      emBorder.Child = disSetting.Rendering();

      Grid.SetRow(emBorder, 1);
      ManagementContentPanel.Children.Add(emBorder);
    }
  }
}
