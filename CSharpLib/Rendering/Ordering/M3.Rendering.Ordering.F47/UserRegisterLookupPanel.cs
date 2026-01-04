using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace M3.Rendering.Ordering
{
  public class UserRegisterLookupPanel : Popup
  {
    private RoutedEventHandler Finish_Process;
    private RoutedEventHandler Cancel_Process;
    private DalHarness rHarness;
    private List<string> dataSource;
    private ComboBox Userlookup;
    public string ContactNumber = string.Empty;
    private DAL_EN_OrderDetails rOrderDetails;

    public UserRegisterLookupPanel(RoutedEventHandler aFinish, RoutedEventHandler aCancel, DalHarness aHarness, DAL_EN_OrderDetails anOrderDetails)
    {
      Finish_Process += aFinish;
      Cancel_Process += aCancel;
      rHarness = aHarness;
      rOrderDetails = anOrderDetails;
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
      Userlookup = new ComboBox();
      Userlookup.IsEditable = true;
      methodBorder.Child = frame;

      Userlookup.Width = this.Width;
      Userlookup.Height = 60;
      Userlookup.FontSize = 20;

      List<DalEntity> users = rHarness.ReadEntities(new DAL_EN_Users());
      List<string> userSource = users.ConvertAll(x => x.Fields["CONTACT"].ValueAsString);
      //dataSource = new List<string>() { "123", "519", "729", "5357" };
      dataSource = userSource;
      Userlookup.ItemsSource = dataSource;
      Userlookup.SelectionChanged += Selection_Changed;
      if (rOrderDetails != null && rOrderDetails.ID_USER.Value >= 0)
      {
        DAL_EN_Users userRegistered = new DAL_EN_Users() { Key = rOrderDetails.ID_USER.Value };
        DalEntity enUser = rHarness.Read(userRegistered);
        if (userRegistered.Key >= 0)
        {
          Userlookup.Text = userRegistered.CONTACT.ValueAsString;
        }
      }
      //Userlookup.OnSelectionChanged += Key_Down;

      KeyPadFrame keyFrame = new KeyPadFrame();
      Grid KeyPad = keyFrame.GenKeyPad(Key_Down);

      DockPanel.SetDock(KeyPad, Dock.Bottom);
      frame.Children.Add(KeyPad);

      DockPanel.SetDock(Userlookup, Dock.Top);
      frame.Children.Add(Userlookup);


      Button finish = new Button();
      finish.Content = "Register";
      finish.Height = 60;
      finish.Click += Finish_Process;
      DockPanel.SetDock(finish, Dock.Bottom);
      frame.Children.Add(finish);

      Button cancel = new Button();
      cancel.Content = "Cancel";
      cancel.Height = 60;
      cancel.Click += Cancel_Process;
      DockPanel.SetDock(cancel, Dock.Bottom);
      frame.Children.Add(cancel);

      this.Child = methodBorder;
    }

    private void Key_Down(object sender, RoutedEventArgs e)
    {
      Button key = sender as Button;
      if (key.Content.ToString().Equals("<="))
      {
        if (Userlookup.Text.Length > 0)
        {
          Userlookup.Text = Userlookup.Text.Substring(0, Userlookup.Text.Length - 1);
        }
      }
      else if (key.Content.ToString().Equals("C"))
      {
        Userlookup.Text = string.Empty;
      }
      else
      {
        Userlookup.Text += key.Content.ToString();
      }

      ContactNumber = Userlookup.Text;
      List<string> filteredSource = dataSource.FindAll(x => x.Contains(Userlookup.Text));
      Userlookup.ItemsSource = filteredSource;
      //Userlookup.IsDropDownOpen = filteredSource.Count > 0;
    }

    private void Selection_Changed(object sender, SelectionChangedEventArgs e)
    {
      ComboBox cmb = sender as ComboBox;
      if (cmb != null && cmb.SelectedItem != null)
      {
        ContactNumber = cmb.SelectedItem.ToString();
      }
    }
  }
}
