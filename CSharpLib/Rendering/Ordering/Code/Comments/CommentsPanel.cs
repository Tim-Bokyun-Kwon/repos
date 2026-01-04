using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.ScheduledOrder;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;

namespace M3.Ordering.Comments
{
  public class CommentsPanel : Popup
  {
    private Window fMain;
    private StackPanel fPanel;
    private RichTextBox fMessage;
    private OD_List rOrderFrame;
    private DAL_EN_Comments fComments;
    private OrderedItem fOrderedItem;
    private int fThemeId = DalConst.KEY_UNDEFINED;
    public const string COMMENT = "Comment";

    public CommentsPanel(Window aMain, OD_List anOrderFrame, OrderedItem anOrderedItem, int aThemeId)
    {
      fMain = aMain;
      rOrderFrame = anOrderFrame;
      fOrderedItem = anOrderedItem;
      fThemeId = aThemeId;
      ReadComments();
      Init();
    }


    private void ReadComments()
    {
      if (fThemeId == DAL_EN_OrderDetails.ThemeId && rOrderFrame.CurrentComment != null)
      {
        fComments = rOrderFrame.CurrentComment;
      }
      else if (fThemeId == DAL_EN_Order_Item.ThemeId && fOrderedItem.MenuComment != null)
      {
        fComments = fOrderedItem.MenuComment;
      }
      else if (fThemeId == DAL_EN_OrderDetails.ThemeId && rOrderFrame.CurrentOrderDetails != null && rOrderFrame.CurrentOrderDetails.Key != DalConst.KEY_UNDEFINED)
      {
        using (DalHarness harness = new DalHarness())
        {
          fComments = new DAL_EN_Comments();
          fComments.ID_ENTITY.Value = rOrderFrame.CurrentOrderDetails.Key;

          FilterOption themeFilter = new FilterOption() { Field = fComments.ThemeId, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
          themeFilter.Field.ValueAsString = fThemeId.ToString();

          DalEntity en = harness.Read(fComments);
          if (en.Key != DalConst.KEY_UNDEFINED)
          {
            fComments = en as DAL_EN_Comments;
          }
        }
      }
      else
      {
        fComments = new DAL_EN_Comments();
      }
    }

    private void Init()
    {


      this.Height = 600;
      this.Width = 500;
      this.VerticalOffset = fMain.Height / 2 - 300;
      this.HorizontalOffset = fMain.Width / 2 - 100;
      this.Placement = PlacementMode.RelativePoint;
      Border border = Gen_Border.RenderBorder();
      fPanel = new StackPanel();
      fPanel.Loaded += OnLoad;
      border.Child = fPanel;

      fMessage = new RichTextBox() { Height = this.Height - 90, FontSize = 40 };
      if (!string.IsNullOrEmpty(fComments.MESSAGE.Value))
      {
        fMessage.Document.Blocks.Clear();
        string[] lines = fComments.MESSAGE.Value.Split('\n');
        foreach (string line in lines)
        {
          fMessage.Document.Blocks.Add(new Paragraph(new Run(line)));
        }
      }
      fPanel.Children.Add(fMessage);

      fPanel.Children.Add(Gen_Grid.GenEmptyRow(10));

      Button save = new Button() { Content = "Save", Height = 50, FontSize = 20, Margin = new Thickness(5), Background = new SolidColorBrush(Colors.LightBlue) };
      save.Click += Save_Click;
      save.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
      Button Cancel = new Button() { Content = "Cancel", Height = 50, FontSize = 20, Margin = new Thickness(5), Background = new SolidColorBrush(Colors.LightPink) };
      Cancel.Click += Cancel_Click;
      Cancel.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;

      GridInfo saveInfo = new GridInfo() { Component = save };
      GridInfo cancelInfo = new GridInfo { Component = Cancel };

      Grid btns = Gen_Grid.RenderGrid(new List<GridInfo>() { saveInfo, cancelInfo });
      fPanel.Children.Add(btns);
      this.Child = border;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
      fMain.IsEnabled = true;
      this.IsOpen = false;
    }


    private void OnLoad(object sender, RoutedEventArgs e)
    {
      fMessage.Focus();
    }


    private void Save_Click(object sender, RoutedEventArgs e)
    {
      string richText = new TextRange(fMessage.Document.ContentStart, fMessage.Document.ContentEnd).Text;
      fComments.MESSAGE.Value = richText.Trim();
      if (fThemeId == DAL_EN_OrderDetails.ThemeId && rOrderFrame.ScheduledOrder != null)
      {
        ScheduleSetting.UpdateComments(rOrderFrame.ScheduledOrder, fComments);
      }

      if (fThemeId == DAL_EN_Order_Item.ThemeId)
      {
        //fOrderedItem.MenuComment = fComments;
        //fOrderedItem.UpdateCommentButton();
        //rOrderFrame.UpdateOrderedItemsKey(fOrderedItem.GetId());
        fOrderedItem.UpdateComment(fComments);

      }
      else
      {
        rOrderFrame.CurrentComment = fComments;
      }

      if (fComments.Key != DalConst.KEY_UNDEFINED)
      {
        using (DalHarness harness = new DalHarness())
        {
          harness.Update(fComments);
        }
      }


      fMain.IsEnabled = true;
      this.IsOpen = false;
    }
    public void Render()
    {
      fMain.IsEnabled = false;
      this.IsOpen = true;
    }
  }
}
