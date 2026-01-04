using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Rendering.Ordering;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace M3.Ordering.Discount
{
  public class DataGrid_Employ
  {
    public DAL_EN_Employees Employee;
    public DataGrid_Employ(DAL_EN_Employees anEmployee)
    {
      Employee = anEmployee;
    }

    public string Name { get => Employee.NAME.Value; }

  }

  public class Employ_Selection : Popup
  {
    protected RoutedEventHandler Finish_Process;
    protected RoutedEventHandler Cancel_Process;
    private FrameworkElement fMain;

    public Employ_Selection(FrameworkElement aMain, RoutedEventHandler aFinish, RoutedEventHandler aCancel)
    {
      Finish_Process += aFinish;
      Cancel_Process += aCancel;
      fMain = aMain;
      Init();
    }


    public virtual void Init()
    {
      Width = 600;
      Height = 600;
      VerticalOffset = 150;
      HorizontalOffset = 150;
      Placement = PlacementMode.RelativePoint;

    }
    StackPanel panel;
    DataGrid grid;
    private void DoRendering()
    {
      using (DalHarness harness = new DalHarness())
      {
        DAL_EN_Employees enEmp = new DAL_EN_Employees();
        FilterOption activeEmp = new FilterOption() { Field = enEmp.IsActive, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
        activeEmp.Field.ValueAsString = "True";
        List<DalEntity> allEmps = harness.ReadEntities(enEmp, new List<FilterOption>() { activeEmp });
        grid = new DataGrid();
        grid.Width = this.Width;
        grid.ItemsSource = allEmps.ConvertAll<DataGrid_Employ>(x => new DataGrid_Employ(x as DAL_EN_Employees));

        Border border = Gen_Border.RenderBorder();
        panel = new StackPanel();
        border.Child = panel;
        panel.Children.Add(grid);

        panel.Children.Add(Gen_Grid.GenEmptyRow(40));

        Button Finish = new Button() { Content = "OK" };
        Finish.Click += OK_Click;
        Button cancel = new Button() { Content = "Cancel" };
        cancel.Click += Cancel_Click;

        List<GridInfo> buttonsInfo = new List<GridInfo>();
        buttonsInfo.Add(new GridInfo() { Component = Finish });
        buttonsInfo.Add(new GridInfo() { Component = cancel });
        panel.Children.Add(Gen_Grid.RenderGrid(buttonsInfo));

        this.Child = border;
      }
    }


    private void OK_Click(object aSender, RoutedEventArgs e)
    {
      object selected = grid.SelectedItem;
      if (selected != null)
      {
        DataGrid_Employ empGrid = selected as DataGrid_Employ;

        fMain.IsEnabled = true;
        this.IsOpen = false;
        Finish_Process?.Invoke(empGrid, e);
      }
    }

    private void Cancel_Click(object aSender, RoutedEventArgs e)
    {
      fMain.IsEnabled = true;
      this.IsOpen = false;
      Cancel_Process?.Invoke(aSender, e);
    }

    public void Rendering()
    {
      DoRendering();
      fMain.IsEnabled = false;
      this.IsOpen = true;
    }
  }
}
