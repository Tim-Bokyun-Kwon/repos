using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace M3.Ordering.StoreCredit
{
  public class StoreCredit_Renderer
  {
    private FrameworkElement rParent;
    private Panel rPanel;
    private double fAmount;
    private RoutedEventHandler fDiscountHandler;

    public StoreCredit_Renderer(FrameworkElement aParent, Panel aPanel, double anAmount, RoutedEventHandler aDiscountHandler)
    {
      rParent = aParent;
      rPanel = aPanel;
      fAmount = anAmount;
      fDiscountHandler = aDiscountHandler;
    }


    //public void Render()
    //{
    //  ComboBox typeOption = new ComboBox() { Height = 35, FontSize = 20 };
    //  using (DalHarness harness = new DalHarness())
    //  {
    //    List<DalEntity> discountTypes = harness.ReadEntities(new DAL_EN_Discount_Type());
    //    typeOption.ItemsSource = discountTypes.ConvertAll(x =>
    //    {
    //      string display = string.Format("{0} {1}%", x.Fields["NAME"].ValueAsString, Convert.ToDouble(x.Fields["RATE"].ValueAsString) * 100);
    //      return new TEXT_Entity(x, display) { BorderBrush = null, IsEnabled = false, Background = new SolidColorBrush(Colors.Transparent) };
    //    });
    //  }
    //  typeOption.SelectionChanged += Option_Changed;
    //  GridInfo methodInfo = new GridInfo() { Component = typeOption };
    //  rPanel.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { methodInfo }));
    //}
  }
}
