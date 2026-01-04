using M3.Dal.Entity;
using System.Windows.Media;

namespace M3.Rendering.Tools
{
  public static class GenColorByOrderStatus
  {
    public static Brush GetBackGroundColor(Ref_Order_Status aStatus)
    {
      switch (aStatus)
      {
        case Ref_Order_Status.Placed:
          return new SolidColorBrush(Colors.LightYellow);
        case Ref_Order_Status.FinishPayment:
          return new SolidColorBrush(Colors.LightGreen);
        case Ref_Order_Status.NotPaid:
          return new SolidColorBrush(Colors.PaleVioletRed);
        case Ref_Order_Status.Scheduled:
          return new SolidColorBrush(Colors.Azure);

      }

      return new SolidColorBrush(Colors.LightGray);
    }
  }
}
