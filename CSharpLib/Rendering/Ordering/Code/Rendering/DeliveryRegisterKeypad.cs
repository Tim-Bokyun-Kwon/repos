using M3.Dal.Entity;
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
  public class DeliveryRegisterKeypad : Popup
  {
    private RoutedEventHandler Finish_Process;
    private RoutedEventHandler Cancel_Process;
    public string DeliveryID = string.Empty;
    private TextBox fDeliveryIdTBL;

    public DeliveryRegisterKeypad(RoutedEventHandler aFinish, RoutedEventHandler aCancel, string aDeliveryID)
    {
      Finish_Process += aFinish;
      Cancel_Process += aCancel;
      DeliveryID = aDeliveryID;
    }

    public void Init()
    {
      Width = 300;
      Height = 600;
      VerticalOffset = 150;
      HorizontalOffset = 150;
      Placement = PlacementMode.RelativePoint;

      Rendering();
    }


    private void Rendering()
    {

      Border methodBorder = new Border();
      methodBorder.Background = new SolidColorBrush(Colors.White);
      methodBorder.BorderThickness = new Thickness(1);
      methodBorder.BorderBrush = new SolidColorBrush(Colors.SlateGray);
      methodBorder.CornerRadius = new CornerRadius(5);

      DockPanel frame = new DockPanel();
      frame.Loaded += OnLoad;
      fDeliveryIdTBL = new TextBox();
      //fDeliveryIdTBL.IsEnabled = false;
      fDeliveryIdTBL.Text = DeliveryID;
      fDeliveryIdTBL.KeyUp += Key_Down;
      methodBorder.Child = frame;

      fDeliveryIdTBL.Width = this.Width;
      fDeliveryIdTBL.Height = 60;
      fDeliveryIdTBL.FontSize = 20;
      fDeliveryIdTBL.Focusable = true;

      KeyPadFrame keyFrame = new KeyPadFrame();
      Grid KeyPad = keyFrame.GenKeyPad(Key_Down);

      DockPanel.SetDock(KeyPad, Dock.Bottom);
      frame.Children.Add(KeyPad);

      DockPanel.SetDock(fDeliveryIdTBL, Dock.Top);
      frame.Children.Add(fDeliveryIdTBL);


      Button cancel = new Button() { Style = Application.Current.Resources["MenuCatRoundButton"] as Style, Background = new SolidColorBrush(Colors.LightPink) };
      cancel.Content = "Cancel";
      cancel.Height = 60;
      cancel.Click += Cancel_Process;
      DockPanel.SetDock(cancel, Dock.Bottom);
      frame.Children.Add(cancel);

      Button finish = new Button() { Style = Application.Current.Resources["MenuCatRoundButton"] as Style, Background = new SolidColorBrush(Colors.LightBlue) };
      finish.Content = "Register";
      finish.Height = 60;
      finish.Click += FinishTransferID_Down;
      finish.Click += Finish_Process;
      DockPanel.SetDock(finish, Dock.Bottom);
      frame.Children.Add(finish);

      this.Child = methodBorder;
    }

    private void OnLoad(object sender, RoutedEventArgs e)
    {
      fDeliveryIdTBL.Focus();
    }

    private void FinishTransferID_Down(object sender, RoutedEventArgs e)
    {
      DeliveryID = fDeliveryIdTBL.Text;
    }

    private void Key_Down(object sender, RoutedEventArgs e)
    {
      if (sender is Button)
      {
        Button key = sender as Button;
        if (key.Content.ToString().Equals("<="))
        {
          if (fDeliveryIdTBL.Text.Length > 1)
          {
            fDeliveryIdTBL.Text = fDeliveryIdTBL.Text.Substring(0, fDeliveryIdTBL.Text.Length - 1);
          }
        }
        else if (key.Content.ToString().Equals("C"))
        {
          fDeliveryIdTBL.Text = string.Empty;
        }
        else
        {
          fDeliveryIdTBL.Text += key.Content.ToString();
        }
      }
      DeliveryID = fDeliveryIdTBL.Text;
    }
  }
}
