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
using System.Windows.Media;

namespace M3.Rendering.Settings
{
  public class EmployeeSettings
  {
    private StackPanel fFrame;
    private static Brush DefaultBackGround;

    public EmployeeSettings()
    {
      fFrame = new StackPanel();
      DefaultBackGround = new Button().Background;
    }

    private Grid GenHeader()
    {
      List<GridInfo> headerInfos = new List<GridInfo>();

      TextBlock nameblock = new TextBlock() { Text = "Name", IsEnabled = false, FontSize = 15 };
      //TextBlock sinblock = new TextBlock() { Text = "SIN", IsEnabled = false, FontSize = 15 };
      TextBlock contactblock = new TextBlock() { Text = "Contact", IsEnabled = false, FontSize = 15 };
      TextBlock addressblock = new TextBlock() { Text = "Address", IsEnabled = false, FontSize = 15 };
      TextBlock TipRateblock = new TextBlock() { Text = "Tip Rate", IsEnabled = false, FontSize = 15 };
      TextBlock HourRateblock = new TextBlock() { Text = "Hour Rate", IsEnabled = false, FontSize = 15 };
      headerInfos.Add(new GridInfo() { Component = nameblock, Width = 2 });
      //headerInfos.Add(new GridInfo() { Component = sinblock, Width = 1 });
      headerInfos.Add(new GridInfo() { Component = contactblock, Width = 2 });
      headerInfos.Add(new GridInfo() { Component = addressblock, Width = 3 });
      headerInfos.Add(new GridInfo() { Component = TipRateblock, Width = 1 });
      headerInfos.Add(new GridInfo() { Component = HourRateblock, Width = 1 });

      Grid header = Gen_Grid.RenderGrid(headerInfos);

      return header;
    }

    public StackPanel Rendering()
    {
      fFrame.Children.Clear();
      Grid header = GenHeader();
      fFrame.Children.Add(header);
      DAL_EN_Employees emp = new DAL_EN_Employees();
      FilterOption filter = new FilterOption() { Field = emp.IsActive, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
      filter.Field.ValueAsString = "true";

      using (DalHarness harness = new DalHarness())
      {
        List<DalEntity> allEmployees = harness.ReadEntities(emp, new List<FilterOption>() { filter });
        foreach (DalEntity en in allEmployees)
        {
          DAL_EN_Employees employee = en as DAL_EN_Employees;

          List<GridInfo> employeeInfos = new List<GridInfo>();
          TextBlock nameblock = new TextBlock() { Text = employee.NAME.Value, IsEnabled = false, FontSize = 13 };
          //TextBlock sinblock = new TextBlock() { Text = employee.SIN.Value, IsEnabled = false, FontSize = 13 };
          //TextBlock contactblock = new TextBlock() { Text = employee.CONTACT.Value, IsEnabled = false, FontSize = 13 };
          //TextBlock addressblock = new TextBlock() { Text = employee.ADDRESS.Value, IsEnabled = false, FontSize = 13 };
          //TextBlock TipRateblock = new TextBlock() { Text = employee.TIP_RATE.ValueAsString, IsEnabled = false, FontSize = 13 };
          //TextBlock HourRateblock = new TextBlock() { Text = employee.HOUR_RATE.ValueAsString, IsEnabled = false, FontSize = 13 };
          employeeInfos.Add(new GridInfo() { Component = nameblock, Width = 2 });
          //employeeInfos.Add(new GridInfo() { Component = sinblock, Width = 1 });
          //employeeInfos.Add(new GridInfo() { Component = contactblock, Width = 2 });
          //employeeInfos.Add(new GridInfo() { Component = addressblock, Width = 3 });
          //employeeInfos.Add(new GridInfo() { Component = TipRateblock, Width = 1 });
          //employeeInfos.Add(new GridInfo() { Component = HourRateblock, Width = 1 });

          Grid em = Gen_Grid.RenderGrid(employeeInfos);
          fFrame.Children.Add(em);
        }
      }

      fFrame.Children.Add(GenCreateEmployee());

      return fFrame;
    }


    private TextBox nameInputblock;
    private TextBox SINInputblock;
    private TextBox ContactInputblock;
    private TextBox AddressInputblock;
    private TextBox TipInputblock;
    private TextBox HourInputblock;

    private StackPanel GenCreateEmployee()
    {
      StackPanel creatingPnl = new StackPanel();
      creatingPnl.Children.Add(new TextBlock() { Text = string.Empty, Height = 25 });

      List<GridInfo> nameInfos = new List<GridInfo>();
      TextBlock nameblock = new TextBlock() { Text = "Name:", IsEnabled = false, FontSize = 13 };
      nameInputblock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
      nameInfos.Add(new GridInfo() { Component = nameblock });
      nameInfos.Add(new GridInfo() { Component = nameInputblock, Width = 3 });
      creatingPnl.Children.Add(Gen_Grid.RenderGrid(nameInfos));

      List<GridInfo> SINInfos = new List<GridInfo>();
      TextBlock SINblock = new TextBlock() { Text = "SIN:", IsEnabled = false, FontSize = 13 };
      SINInputblock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
      SINInfos.Add(new GridInfo() { Component = SINblock });
      SINInfos.Add(new GridInfo() { Component = SINInputblock, Width = 3 });
      creatingPnl.Children.Add(Gen_Grid.RenderGrid(SINInfos));

      List<GridInfo> ContactInfos = new List<GridInfo>();
      TextBlock Contactblock = new TextBlock() { Text = "Contact:", IsEnabled = false, FontSize = 13 };
      ContactInputblock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
      ContactInfos.Add(new GridInfo() { Component = Contactblock });
      ContactInfos.Add(new GridInfo() { Component = ContactInputblock, Width = 3 });
      creatingPnl.Children.Add(Gen_Grid.RenderGrid(ContactInfos));

      List<GridInfo> AddressInfos = new List<GridInfo>();
      TextBlock Addressblock = new TextBlock() { Text = "Address:", IsEnabled = false, FontSize = 13 };
      AddressInputblock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
      AddressInfos.Add(new GridInfo() { Component = Addressblock });
      AddressInfos.Add(new GridInfo() { Component = AddressInputblock, Width = 3 });
      creatingPnl.Children.Add(Gen_Grid.RenderGrid(AddressInfos));

      List<GridInfo> TipInfos = new List<GridInfo>();
      TextBlock Tipblock = new TextBlock() { Text = "Tip Rate:", IsEnabled = false, FontSize = 13 };
      TipInputblock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
      TipInfos.Add(new GridInfo() { Component = Tipblock });
      TipInfos.Add(new GridInfo() { Component = TipInputblock, Width = 3 });
      creatingPnl.Children.Add(Gen_Grid.RenderGrid(TipInfos));

      List<GridInfo> HourInfos = new List<GridInfo>();
      TextBlock Hourblock = new TextBlock() { Text = "Hour Rate:", IsEnabled = false, FontSize = 13 };
      HourInputblock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
      HourInfos.Add(new GridInfo() { Component = Hourblock });
      HourInfos.Add(new GridInfo() { Component = HourInputblock, Width = 3 });
      creatingPnl.Children.Add(Gen_Grid.RenderGrid(HourInfos));

      List<GridInfo> emptyRowInfo1 = new List<GridInfo>();
      emptyRowInfo1.Add(new GridInfo() { Component = new TextBlock() { Height = 20 } });
      Grid emptyRow1 = Gen_Grid.RenderGrid(emptyRowInfo1);
      creatingPnl.Children.Add(emptyRow1);

      Button CreateBTN = new Button() { Content = "Create", FontSize = 25 };
      CreateBTN.Click += Create_Click;
      List<GridInfo> btnInfos = new List<GridInfo>();
      btnInfos.Add(new GridInfo() { Component = CreateBTN, Width = 1 });
      btnInfos.Add(new GridInfo() { Component = new TextBlock(), Width = 3 });
      creatingPnl.Children.Add(Gen_Grid.RenderGrid(btnInfos));


      return creatingPnl;
    }

    private void Create_Click(object sender, RoutedEventArgs e)
    {
      bool canProceed = true;

      string name = nameInputblock.Text;
      if (string.IsNullOrEmpty(name))
      {
        canProceed = false;
        nameInputblock.Background = new SolidColorBrush(Colors.Red);
      }
      else
      {
        nameInputblock.Background = DefaultBackGround;
      }

      string sin = SINInputblock.Text;
      if (string.IsNullOrEmpty(sin))
      {
        canProceed = false;
        SINInputblock.Background = new SolidColorBrush(Colors.Red);
      }
      else
      {
        SINInputblock.Background = DefaultBackGround;
      }

      string contact = ContactInputblock.Text;
      if (string.IsNullOrEmpty(contact))
      {
        canProceed = false;
        ContactInputblock.Background = new SolidColorBrush(Colors.Red);
      }
      else
      {
        ContactInputblock.Background = DefaultBackGround;
      }

      string address = AddressInputblock.Text;
      if (string.IsNullOrEmpty(sin))
      {
        canProceed = false;
        AddressInputblock.Background = new SolidColorBrush(Colors.Red);
      }
      else
      {
        AddressInputblock.Background = DefaultBackGround;
      }

      string tip = TipInputblock.Text;
      double tipRate = 0;
      if (string.IsNullOrEmpty(tip) || !double.TryParse(tip, out tipRate))
      {
        canProceed = false;
        TipInputblock.Background = new SolidColorBrush(Colors.Red);
      }
      else
      {
        TipInputblock.Background = DefaultBackGround;
      }

      string hour = HourInputblock.Text;
      double hourRate = 0;
      if (string.IsNullOrEmpty(hour) || !double.TryParse(hour, out hourRate))
      {
        canProceed = false;
        HourInputblock.Background = new SolidColorBrush(Colors.Red);
      }
      else
      {
        HourInputblock.Background = DefaultBackGround;
      }

      if (canProceed)
      {
        using (DalHarness harness = new DalHarness())
        {
          DAL_EN_Employees emp = new DAL_EN_Employees();
          emp.NAME.Value = name;
          emp.SIN.Value = sin;
          emp.CONTACT.Value = contact;
          emp.ADDRESS.Value = address;
          emp.TIP_RATE.Value = tipRate;
          emp.HOUR_RATE.Value = hourRate;
          emp.IsActive.Value = true;

          harness.Insert(emp);
        }

        Rendering();
      }
    }
  }
}
