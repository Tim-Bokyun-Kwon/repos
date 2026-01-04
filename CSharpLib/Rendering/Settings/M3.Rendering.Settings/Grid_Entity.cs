using M3.Dal.Entity;
using M3.Rendering.Ordering;
using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using M3.Dal.Harness;
using System.Windows;

namespace M3.Rendering.Tools
{
  public class GridEntityInfo
  {
    public DalEntity anEntity { get; set; }
    public DalHarness aHarness { get; set; }
    public RoutedEventHandler anUpdateHandler { get; set; }
    public RoutedEventHandler aRemoveHandler { get; set; }
    public List<GridInfo> anExternalInfo { get; set; }
  }

  public class Grid_Entity
  {
    public delegate void Grid_EntityEventHandler(object aSender, object anInfo, RoutedEventArgs e);

    private DalHarness rHarness;
    private DalEntity fEntity;
    private Dictionary<string, TextBox> fInputLookup;
    private Grid_EntityEventHandler rUpdateHandler;
    private Grid_EntityEventHandler rRemoveHandler;
    List<GridInfo> rExternalInfo;

    public Grid_Entity(DalEntity anEntity, DalHarness aHarness, Grid_EntityEventHandler anUpdateHandler, Grid_EntityEventHandler aRemoveHandler, List<GridInfo> anExternalInfo)
    {
      fEntity = anEntity;
      rHarness = aHarness;
      rUpdateHandler = anUpdateHandler;
      rRemoveHandler = aRemoveHandler;
      rExternalInfo = anExternalInfo;
      if (rExternalInfo == null)
      {
        rExternalInfo = new List<GridInfo>();
      }
      fInputLookup = new Dictionary<string, TextBox>();
    }

    public Grid RenderHeader()
    {
      List<GridInfo> Infos = new List<GridInfo>();
      foreach (DalField field in fEntity.Fields.Values)
      {
        if (field.IsVisible)
        {
          TextBlock header = new TextBlock() { Text = field.FieldName, IsEnabled = false, FontSize = 13 };
          Infos.Add(new GridInfo() { Component = header });
        }
      }

      //adding columns as place holder for buttons
      for (int idx = 0; idx < rExternalInfo.Count + 2; idx++)
      {
        string displayText = string.Empty;
        if (rExternalInfo.Count > idx)
        {
          GridInfo info = rExternalInfo[idx];
          if (info.Component is TextBox)
          {
            //displayText = ((TextBox)info.Component).Text;
            continue;
          }
        }
        TextBlock plcaseHolder = new TextBlock() { Text = displayText, IsEnabled = false, FontSize = 13 };
        Infos.Add(new GridInfo() { Component = plcaseHolder });
      }
      return Gen_Grid.RenderGrid(Infos);
    }

    public Grid Rendering()
    {
      List<GridInfo> Infos = new List<GridInfo>();
      foreach (DalField field in fEntity.Fields.Values)
      {
        TextBox input = new TextBox() { Text = field.ValueAsString, FontSize = 13, Background = new SolidColorBrush(Colors.White) };
        fInputLookup[field.FieldName] = input;
        if (field.IsVisible)
        {
          Infos.Add(new GridInfo() { Component = input });
        }
      }

      Infos.AddRange(rExternalInfo);

      BTN_Entity btnUpdate = new BTN_Entity(fEntity, rHarness, Update_Click, "Update");
      Infos.Add(new GridInfo() { Component = btnUpdate });

      BTN_Entity btnRemove = new BTN_Entity(fEntity, rHarness, Remove_Click, "Remove");
      Infos.Add(new GridInfo() { Component = btnRemove });


      return Gen_Grid.RenderGrid(Infos);
    }

    private void Update_Click(object aSander, RoutedEventArgs e)
    {
      rUpdateHandler?.Invoke(aSander, fInputLookup, e);
      foreach (DalField field in fEntity.Fields.Values)
      {
        field.ValueAsString = fInputLookup[field.FieldName].Text;
      }

      rHarness.Update(fEntity);
    }

    private void Remove_Click(object aSander, RoutedEventArgs e)
    {
      rHarness.Delete(fEntity);
      rRemoveHandler?.Invoke(aSander, fInputLookup, e);
    }
  }
}
