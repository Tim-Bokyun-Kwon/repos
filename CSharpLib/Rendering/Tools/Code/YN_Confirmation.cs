using M3.Rendering.Ordering;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace M3.Rendering.Settings
{
  public class YN_Confirmation : Popup
  {
    private RoutedEventHandler fOKHandler;
    private StackPanel fFrame;
    private object fSender;

    public YN_Confirmation(RoutedEventHandler anOKHandler, object aSender)
    {
      fOKHandler = anOKHandler;
      fSender = aSender;
      Init();
    }

    private void Init()
    {
      this.Height = 100;
      this.Width = 400;
      this.VerticalOffset = 312;
      this.HorizontalOffset = 500;
      this.Placement = PlacementMode.RelativePoint;
      Border border = Gen_Border.RenderBorder();
      fFrame = new StackPanel();
      border.Child = fFrame;
      this.Child = border;

      GridInfo proceed = new GridInfo() { Component = new TextBox() { Text = "Do you really proceed?", FontSize = 15, IsEnabled = false } };
      fFrame.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { proceed }));

      List<GridInfo> buttons = new List<GridInfo>();
      Button ok = new Button() { Content = "OK" };
      ok.Click += OK_Click;
      buttons.Add(new GridInfo() { Component = ok });
      Button no = new Button() { Content = "NO" };
      no.Click += NO_Click;
      buttons.Add(new GridInfo() { Component = no });

      fFrame.Children.Add(Gen_Grid.RenderGrid(buttons));
    }

    public void Render()
    {
      this.IsOpen = true;
    }

    private void OK_Click(object aSender, RoutedEventArgs e)
    {
      fOKHandler?.Invoke(fSender, e);
      this.IsOpen = false;
    }

    private void NO_Click(object aSender, RoutedEventArgs e)
    {
      this.IsOpen = false;
    }
  }
}
