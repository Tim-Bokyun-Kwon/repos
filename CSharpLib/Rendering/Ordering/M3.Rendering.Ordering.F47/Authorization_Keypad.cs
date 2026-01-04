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
  public class Authorization_Keypad : Popup
  {
    private Window fMain;
    private TextBox fKeyPressed = new TextBox();
    private static string fPassCode;
    private static string fAdminPassCode;
    private RoutedEventHandler fFinishHandler;
    private bool fIsAdmin;

    public Authorization_Keypad(Window aMain, RoutedEventHandler aFinishHandler, bool IsAdmin = false)
    {
      fMain = aMain;
      fFinishHandler += aFinishHandler;
      fIsAdmin = IsAdmin;
      Init();
    }

    public static void RegisterPassCode(string aPassCode, string AdminPassCode)
    {
      fPassCode = aPassCode;
      fAdminPassCode = AdminPassCode;
    }

    private void Init()
    {
      this.Height = 600;
      this.Width = 300;
      this.VerticalOffset = fMain.Height / 2 - 300;
      this.HorizontalOffset = fMain.Width / 2 - 100;
      this.Placement = PlacementMode.RelativePoint;


      //showing pop up so that user sets startup cash
      DockPanel trackPnl = new DockPanel();
      fKeyPressed.Text = string.Empty;
      fKeyPressed.FontSize = 20;
      fKeyPressed.TextAlignment = TextAlignment.Center;
      fKeyPressed.IsEnabled = false;
      DockPanel.SetDock(fKeyPressed, Dock.Top);
      trackPnl.Children.Add(fKeyPressed);

      GenCalcKeyPad fGenkeypad = new GenCalcKeyPad();
      fGenkeypad.UpdateAmount += UpdateAmount;
      Grid keypad = fGenkeypad.RenderKeyPad();

      DockPanel.SetDock(keypad, Dock.Bottom);
      trackPnl.Children.Add(keypad);

      Button cancel = new Button();
      cancel.Content = "Cancel";
      cancel.Click += Cancel_Click;
      cancel.Height = 60;

      DockPanel.SetDock(cancel, Dock.Bottom);
      trackPnl.Children.Add(cancel);

      Button Finish = new Button();
      Finish.Content = "Finish";
      Finish.Click += CashTrackFinish_Click;
      Finish.Height = 60;

      DockPanel.SetDock(Finish, Dock.Bottom);
      trackPnl.Children.Add(Finish);


      Border border = new Border();
      border.Background = new SolidColorBrush(Colors.White);
      border.BorderThickness = new Thickness(1);
      border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
      border.CornerRadius = new CornerRadius(5);
      border.Child = trackPnl;
      this.Child = border;
    }

    public void Render()
    {
      fMain.IsEnabled = false;
      this.IsOpen = true;
    }


    public static bool IsAuthorized(string aPassCode, bool IsAdmin)
    {
      return IsAdmin ? aPassCode == fAdminPassCode : aPassCode == fPassCode;
    }

    private void UpdateAmount(double anAmount)
    {
      fKeyPressed.Text = string.Format("{0}", anAmount * 100);
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
      fMain.IsEnabled = true;
      this.IsOpen = false;
    }


    private void CashTrackFinish_Click(object sender, RoutedEventArgs e)
    {
      if (IsAuthorized(fKeyPressed.Text, fIsAdmin))
      {
        fMain.IsEnabled = true;
        fFinishHandler?.Invoke(sender, e);
        this.IsOpen = false;
      }
      else
      {
        fKeyPressed.Background = new SolidColorBrush(Colors.Red);
      }
    }
  }
}
