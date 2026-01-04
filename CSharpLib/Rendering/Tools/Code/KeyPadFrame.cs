using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public class KeyPadFrame
  {
    public Grid GenKeyPad(RoutedEventHandler aHandler)
    {
      Grid fKeyPad = new Grid();
      fKeyPad.Height = 65 * 4;

      ColumnDefinition fCol = new ColumnDefinition();
      //fCol.Width = new GridLength(3, GridUnitType.Star);
      ColumnDefinition sCol = new ColumnDefinition();
      //sCol.Width = new GridLength(3, GridUnitType.Star);
      ColumnDefinition tCol = new ColumnDefinition();
      //tCol.Width = new GridLength(3, GridUnitType.Star);

      fKeyPad.ColumnDefinitions.Add(fCol);
      fKeyPad.ColumnDefinitions.Add(sCol);
      fKeyPad.ColumnDefinitions.Add(tCol);
      for (int idxRow = 0; idxRow < 4; idxRow++)
      {
        RowDefinition rowDef = new RowDefinition();
        rowDef.Height = new GridLength(65);

        fKeyPad.RowDefinitions.Add(rowDef);
      }

      for (int idx = 1; idx <= 9; idx++)
      {
        Button btn = new Button();
        btn.Content = idx.ToString();
        btn.Click += aHandler;
        btn.MinWidth = 100;
        btn.FontSize = 20;
        btn.HorizontalAlignment = HorizontalAlignment.Center;
        btn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
        btn.Margin = new Thickness(3);


        Grid.SetRow(btn, (idx - 1) / 3);
        Grid.SetColumn(btn, (idx - 1) % 3);
        fKeyPad.Children.Add(btn);
      }

      Button dotbtn = new Button();
      dotbtn.Content = "C";
      dotbtn.Click += aHandler;
      dotbtn.MinWidth = 100;
      dotbtn.FontSize = 20;
      dotbtn.HorizontalAlignment = HorizontalAlignment.Center;
      dotbtn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
      dotbtn.Margin = new Thickness(3);

      Grid.SetRow(dotbtn, 3);
      Grid.SetColumn(dotbtn, 0);
      fKeyPad.Children.Add(dotbtn);

      Button zerobtn = new Button();
      zerobtn.Content = "0";
      zerobtn.Click += aHandler;
      zerobtn.MinWidth = 100;
      zerobtn.FontSize = 20;
      zerobtn.HorizontalAlignment = HorizontalAlignment.Center;
      zerobtn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
      zerobtn.Margin = new Thickness(3);

      Grid.SetRow(zerobtn, 3);
      Grid.SetColumn(zerobtn, 1);
      fKeyPad.Children.Add(zerobtn);

      Button backbtn = new Button();
      backbtn.Content = "<=";
      backbtn.Click += aHandler;
      backbtn.MinWidth = 100;
      backbtn.FontSize = 20;
      backbtn.HorizontalAlignment = HorizontalAlignment.Center;
      backbtn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
      backbtn.Margin = new Thickness(3);

      Grid.SetRow(backbtn, 3);
      Grid.SetColumn(backbtn, 2);
      fKeyPad.Children.Add(backbtn);

      return fKeyPad;
    }
  }
}
