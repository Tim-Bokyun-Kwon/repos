using M3.Dal.Harness;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace M3.Rendering.Tools
{
  public abstract class ProcessPopupPanel : Popup
  {
    protected RoutedEventHandler Finish_Process;
    protected RoutedEventHandler Cancel_Process;
    protected DalHarness rHarness;

    public ProcessPopupPanel(RoutedEventHandler aFinish, RoutedEventHandler aCancel, DalHarness aHarness)
    {
      Finish_Process += aFinish;
      Cancel_Process += aCancel;
      rHarness = aHarness;
    }


    public virtual void Init()
    {
      Width = 300;
      Height = 600;
      VerticalOffset = 150;
      HorizontalOffset = 150;
      Placement = PlacementMode.RelativePoint;

      Rendering();
    }

    protected abstract void Rendering();
  }
}
