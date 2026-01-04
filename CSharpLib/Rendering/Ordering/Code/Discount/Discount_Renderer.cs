using M3.Dal.Entity;
using M3.Dal.Fields;
using M3.Dal.Harness;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Ordering.Discount
{
  public class Discount_Renderer
  {
    private FrameworkElement rParent;
    private Panel rPanel;
    private double fAmount;
    private RoutedEventHandler fDiscountHandler;

    public const string FLD_ID_EMP = "ID_EMP";

    public Discount_Renderer(FrameworkElement aParent, Panel aPanel, double anAmount, RoutedEventHandler aDiscountHandler)
    {
      rParent = aParent;
      rPanel = aPanel;
      fAmount = anAmount;
      fDiscountHandler = aDiscountHandler;
    }

    public void Render()
    {
      ComboBox typeOption = new ComboBox() { Height = 35, FontSize = 20 };
      using (DalHarness harness = new DalHarness())
      {
        List<DalEntity> discountTypes = harness.ReadEntities(new DAL_EN_Discount_Type());
        typeOption.ItemsSource = discountTypes.ConvertAll(x =>
        {
          string display = string.Format("{0} {1}%", x.Fields["NAME"].ValueAsString, Convert.ToDouble(x.Fields["RATE"].ValueAsString) * 100);
          return new TEXT_Entity(x, display) { BorderBrush = null, IsEnabled = false, Background = new SolidColorBrush(Colors.Transparent) };
        });
      }
      typeOption.SelectionChanged += Option_Changed;
      GridInfo methodInfo = new GridInfo() { Component = typeOption };
      rPanel.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { methodInfo }));
    }

    private BTN_Entity DiscountFinish;
    private DAL_EN_Ref_PaymentMethod DiscountEnPayment;

    private void Option_Changed(object sender, SelectionChangedEventArgs e)
    {
      ComboBox cmb = sender as ComboBox;
      if (cmb != null && cmb.SelectedItem != null)
      {
        TEXT_Entity selectedItem = cmb.SelectedItem as TEXT_Entity;
        DAL_EN_Discount_Type disType = selectedItem.Entity as DAL_EN_Discount_Type;

        List<GridInfo> genInfo = new List<GridInfo>();
        double disAmount = Math.Round(fAmount * disType.RATE.Value, 2, MidpointRounding.ToEven);
        TextBlock amount = new TextBlock() { Text = string.Format("${0:N2}", disAmount), FontSize = 20, Height = 35 };
        genInfo.Add(new GridInfo() { Component = amount });
        DiscountEnPayment = new DAL_EN_Ref_PaymentMethod();
        DiscountEnPayment.Key = disType.ID.Value;
        DiscountEnPayment.DESCRIPTION.Value = selectedItem.Text;
        DiscountEnPayment.Fields.Add("Amount", new DalField_Float("Amount") { Value = disAmount });

        DiscountFinish = new BTN_Entity(DiscountEnPayment, fDiscountHandler, "Select");
        if (disType.IsOnlyForEmployee.Value)
        {
          //add employee selection
          Button empSelect = new Button() { Content = "Employee" };
          empSelect.Click += SelectEmployee_Click;
          DiscountFinish.IsEnabled = false;

          genInfo.Add(new GridInfo() { Component = empSelect });
        }

        if (rPanel.Children.Count > 1)
        {
          rPanel.Children.RemoveRange(1, rPanel.Children.Count - 1);
        }
        genInfo.Add(new GridInfo() { Component = DiscountFinish });
        GridInfo finishInfo = new GridInfo() { Component = DiscountFinish };
        rPanel.Children.Add(Gen_Grid.RenderGrid(genInfo));
      }

    }

    private void SelectEmployee_Click(object aSender, RoutedEventArgs e)
    {
      Employ_Selection empSelectRender = new Employ_Selection(rParent, SelectEmployeeFinish_Click, null);
      empSelectRender.Rendering();
    }

    private void SelectEmployeeFinish_Click(object aSender, RoutedEventArgs e)
    {
      DataGrid_Employ empGridData = aSender as DataGrid_Employ;
      if (empGridData != null)
      {
        DiscountEnPayment.Fields[FLD_ID_EMP] = new DalField_Integer(FLD_ID_EMP, empGridData.Employee.Key);
        DiscountFinish.IsEnabled = true;
      }
    }
  }
}
