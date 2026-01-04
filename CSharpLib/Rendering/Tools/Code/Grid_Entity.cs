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
using System.Data;
using Newtonsoft.Json.Linq;

namespace M3.Rendering.Tools
{
    public class GridEntityInfo
    {
        public DalEntity Entity { get; set; }
        public Grid_EntityEventHandler UpdateOnline { get; set; }
        public Grid_EntityEventHandler UpdateHandler { get; set; }
        public Grid_EntityEventHandler RemoveHandler { get; set; }
        public Grid_FieldDecoratorWithComboValue FieldUpdatorWithComboBox { get; set; }
        public List<GridInfo> ExternalInfo { get; set; }

        public bool UpdateToDB { get; set; } = true;

        public GridEntityInfo()
        {
            ExternalInfo = new List<GridInfo>();
        }
    }

    public delegate void Grid_EntityEventHandler(object aSender, object anInfo, object entityInfo, RoutedEventArgs e);
    public delegate void Grid_FieldDecoratorWithComboValue(DalField aField, ComboBox aComboBox);

    public class Grid_Entity
    {
        private GridEntityInfo rEntityInfo;

        //private DalEntity fEntity;
        private Dictionary<string, Control> fInputLookup;
        //private Grid_EntityEventHandler rUpdateHandler;
        //private Grid_EntityEventHandler rRemoveHandler;
        //private Grid_EntityEventHandler rComboConverter;
        //List<GridInfo> rExternalInfo;

        public Grid_Entity(GridEntityInfo anEntityInfo)
        {
            rEntityInfo = anEntityInfo;


            //fEntity = anEntity;
            //rUpdateHandler = anUpdateHandler;
            //rRemoveHandler = aRemoveHandler;
            //rExternalInfo = anExternalInfo;
            //if (rExternalInfo == null)
            //{
            //  rExternalInfo = new List<GridInfo>();
            //}
            fInputLookup = new Dictionary<string, Control>();
        }

        public Grid RenderHeader()
        {
            List<GridInfo> Infos = new List<GridInfo>();
            foreach (DalField field in rEntityInfo.Entity.Fields.Values)
            {
                if (field.IsVisible)
                {
                    TextBlock header = new TextBlock() { Text = field.FieldName, IsEnabled = false, FontSize = 14 };
                    Infos.Add(new GridInfo() { Component = header, Height = 40, Width = 2 });
                }
            }

            //adding columns as place holder for buttons
            for (int idx = 0; idx < rEntityInfo.ExternalInfo.Count + 2; idx++)
            {
                string displayText = string.Empty;
                if (rEntityInfo.ExternalInfo.Count > idx)
                {
                    GridInfo info = rEntityInfo.ExternalInfo[idx];
                    if (info.Component is TextBox)
                    {
                        //displayText = ((TextBox)info.Component).Text;
                        continue;
                    }
                }
                TextBlock plcaseHolder = new TextBlock() { Text = displayText, IsEnabled = false, FontSize = 13 };
                Infos.Add(new GridInfo() { Component = plcaseHolder, Width = 0.7 });
                TextBlock plcaseHolder1 = new TextBlock() { Text = displayText, IsEnabled = false, FontSize = 13 };
                Infos.Add(new GridInfo() { Component = plcaseHolder1, Width = 0.7 });
            }
            return Gen_Grid.RenderGrid(Infos);
        }

        public Grid Rendering()
        {
            List<GridInfo> Infos = new List<GridInfo>();
            foreach (DalField field in rEntityInfo.Entity.Fields.Values)
            {
                string value = string.Empty;
                int key = DalConst.KEY_UNDEFINED;
                if (!string.IsNullOrWhiteSpace(field.ParentTableName) && int.TryParse(field.ValueAsString, out key))
                {
                    using (DalHarness harness = new DalHarness())
                    {
                        DalEntity dalEntity = harness.CreateEntityByTableName(field.ParentTableName);
                        dalEntity.Key = key;
                        harness.Read(dalEntity);
                        if (dalEntity.Fields.ContainsKey(field.ParentValueColumn))
                        {
                            value = dalEntity.Fields[field.ParentValueColumn].ValueAsString;
                        }
                    }
                }
                else
                {
                    value = field.ValueAsString;
                }

                Control input = CreateFieldControl(field);
                if (field.ExtendedObject != null)
                {
                    fInputLookup[field.FieldName] = (Control)field.ExtendedObject;
                }
                else
                {
                    fInputLookup[field.FieldName] = input;
                }

                if (field.IsVisible)
                {
                    if (field.ExtendedObject != null)
                    {
                        Infos.Add(new GridInfo() { Component = (Control)field.ExtendedObject });
                    }
                    else
                    {
                        Infos.Add(new GridInfo() { Component = input });
                    }
                }
            }

            Infos.AddRange(rEntityInfo.ExternalInfo);

            BTN_Entity btnUpdate = new BTN_Entity(rEntityInfo.Entity, Update_Click, "Update");
            btnUpdate.Background = new SolidColorBrush(Colors.LightBlue);
            btnUpdate.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            Infos.Add(new GridInfo() { Component = btnUpdate, Width = 0.7, Height = 40 });

            BTN_Entity btnRemove = new BTN_Entity(rEntityInfo.Entity, Remove_Click, "Remove");
            btnRemove.Background = new SolidColorBrush(Colors.LightPink);
            btnRemove.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            Infos.Add(new GridInfo() { Component = btnRemove, Width = 0.7 });

            return Gen_Grid.RenderGrid(Infos);
        }

        private Control CreateFieldControl(DalField dalField)
        {
            if (dalField == null)
                return null;

            if (dalField is DalField_Boolean boolField)
            {
                CheckBox Check = new CheckBox() { IsChecked = boolField.Value, Margin = new Thickness(35, 4, 0, 0) };
                return Check;
            }
            else
            {
                TextBox input = new TextBox() { Text = dalField.ValueAsString, FontSize = 14, Background = new SolidColorBrush(Colors.White), VerticalAlignment = VerticalAlignment.Center, Height = 40 };
                return input;
            }
        }

        public void UpdateFields()
        {
            foreach (DalField field in rEntityInfo.Entity.Fields.Values)
            {
                if (fInputLookup[field.FieldName] is TextBox)
                {
                    field.ValueAsString = ((TextBox)fInputLookup[field.FieldName]).Text;
                }
                else if (fInputLookup[field.FieldName] is ComboBox)
                {
                    rEntityInfo.FieldUpdatorWithComboBox?.Invoke(field, (ComboBox)fInputLookup[field.FieldName]);
                }
                else if (fInputLookup[field.FieldName] is CheckBox)
                {
                    field.ValueAsString = ((CheckBox)fInputLookup[field.FieldName]).IsChecked.Value.ToString();
                }
            }
        }

        public void UpdateToDb()
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Update(rEntityInfo.Entity);
            }
        }

        private void Update_Click(object aSander, RoutedEventArgs e)
        {
            BTN_Entity btn = aSander as BTN_Entity;
            try
            {
                btn.Background = new SolidColorBrush(Colors.LightYellow);
                UpdateFields();
                if (rEntityInfo.UpdateToDB)
                {
                    UpdateToDb();
                }
                btn.Background = new SolidColorBrush(Colors.LightGreen);
                rEntityInfo.UpdateHandler?.Invoke(aSander, fInputLookup, rEntityInfo, e);
            }
            catch (Exception ex)
            {
                btn.Background = new SolidColorBrush(Colors.Red);
            }
        }

        private void Remove_Click(object aSander, RoutedEventArgs e)
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Delete(rEntityInfo.Entity);
            }
            rEntityInfo.RemoveHandler?.Invoke(aSander, fInputLookup, rEntityInfo, e);
        }
    }
}
