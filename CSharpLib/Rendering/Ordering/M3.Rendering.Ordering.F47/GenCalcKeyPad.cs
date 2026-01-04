using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public delegate void FuncUpdateAmount(double anAmount);

  public class GenCalcKeyPad
  {
    private Grid fKeyPad;

    public FuncUpdateAmount UpdateAmount { get; set; }
    public decimal CustomAmount = 0;

    public GenCalcKeyPad()
    {
      Init();
    }

    private void Init()
    {
      KeyPadFrame kpFrame = new KeyPadFrame();
      fKeyPad = kpFrame.GenKeyPad(CustomNumber);
    }

    public Grid RenderKeyPad()
    {
      return fKeyPad;
    }

    private void CustomNumber(object sender, RoutedEventArgs e)
    {
      Button btn = sender as Button;
      int number = 0;
      if (int.TryParse(btn.Content.ToString(), out number))
      {
        CustomAmount = Decimal.Multiply(CustomAmount, 10) + Decimal.Multiply(number, (decimal)0.01);
      }
      else if (btn.Content.ToString().Equals("<="))
      {
        CustomAmount = Decimal.Divide(Math.Truncate(Decimal.Multiply(CustomAmount, 10)), 100);
      }
      else if (btn.Content.ToString().Equals("C"))
      {
        CustomAmount = 0;
      }

      if (UpdateAmount != null)
      {
        UpdateAmount((double)CustomAmount);
      }
    }
  }
}
