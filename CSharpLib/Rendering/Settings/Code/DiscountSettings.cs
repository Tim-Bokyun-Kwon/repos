using M3.Dal.Entity;
using M3.Dal.Fields;
using M3.Dal.Harness;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.Settings
{
    public class DiscountSettings
    {
        private ScrollViewer fContentScrol;
        private StackPanel fFrame;
        private StackPanel fDetailsPnl;
        public DiscountSettings(StackPanel aDetailsPnl)
        {
            fContentScrol = new ScrollViewer();
            fFrame = new StackPanel();
            fContentScrol.Content = fFrame;
            fDetailsPnl = aDetailsPnl;
        }


        private void GenMenuInputs(StackPanel aPanel, string aBtnName, RoutedEventHandler aCreateHandler, ref TextBox anID, ref TextBox aName, ref TextBox aRate, ref ComboBox aRestriction, ref CheckBox IsOblyEmp)
        {
            aPanel.Children.Add(Gen_Grid.GenEmptyRow(18));

            List<GridInfo> nameInfos = new List<GridInfo>();
            TextBlock nameblock = new TextBlock() { Text = "ID:", IsEnabled = false, FontSize = 13 };
            anID = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            nameInfos.Add(new GridInfo() { Component = nameblock });
            nameInfos.Add(new GridInfo() { Component = anID, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(nameInfos));

            List<GridInfo> descInfos = new List<GridInfo>();
            TextBlock SINblock = new TextBlock() { Text = "Name:", IsEnabled = false, FontSize = 13 };
            aName = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            descInfos.Add(new GridInfo() { Component = SINblock });
            descInfos.Add(new GridInfo() { Component = aName, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(descInfos));

            List<GridInfo> priceInfos = new List<GridInfo>();
            TextBlock Contactblock = new TextBlock() { Text = "Rate:", IsEnabled = false, FontSize = 13 };
            aRate = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            priceInfos.Add(new GridInfo() { Component = Contactblock });
            priceInfos.Add(new GridInfo() { Component = aRate, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(priceInfos));

            List<GridInfo> restrictionInfos = new List<GridInfo>();
            TextBlock resBlock = new TextBlock() { Text = "Restriction:", IsEnabled = false, FontSize = 13 };
            restrictionInfos.Add(new GridInfo() { Component = resBlock });
            restrictionInfos.Add(new GridInfo() { Component = aRestriction, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(restrictionInfos));

            List<GridInfo> isOnlyEmpInfos = new List<GridInfo>();
            TextBlock empBlock = new TextBlock() { Text = "Is Only For Employee:", IsEnabled = false, FontSize = 13 };
            IsOblyEmp = new CheckBox() { Margin = new Thickness(-1, 4, 0, 0) };
            isOnlyEmpInfos.Add(new GridInfo() { Component = empBlock });
            isOnlyEmpInfos.Add(new GridInfo() { Component = IsOblyEmp, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(isOnlyEmpInfos));

            aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));

            Button CreateBTN = new Button() { Content = aBtnName, FontSize = 20 };
            CreateBTN.Click += aCreateHandler;
            List<GridInfo> btnInfos = new List<GridInfo>();
            btnInfos.Add(new GridInfo() { Component = CreateBTN, Width = 1 });
            btnInfos.Add(new GridInfo() { Component = new TextBlock(), Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(btnInfos));
        }

        private TextBox IDInputBlock;
        private TextBox NameInputBlock;
        private TextBox RateInputBlock;
        private ComboBox Restrictions;
        private CheckBox IsOnlyEmp;

        private void DecorateRestriction()
        {
            Restrictions = new ComboBox();
            List<string> sources = new List<string>();
            foreach (int value in Enum.GetValues(typeof(Ref_Restriction_Type)))
            {
                Ref_Restriction_Type restriction = (Ref_Restriction_Type)value;
                sources.Add(RestrictionType.GetRestrictionName(restriction));
            }

            Restrictions.ItemsSource = sources;
        }

        private void RenderingDiscountTyes(StackPanel aPanel)
        {
            aPanel.Children.Clear();

            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> discountTypes = harness.ReadEntities(new DAL_EN_Discount_Type());
                //bool showHeader = true;
                foreach (DalEntity en in discountTypes)
                {
                    DAL_EN_Discount_Type disType = en as DAL_EN_Discount_Type;
                    disType.PKEY.IsVisible = false;
                    ComboBox extCombo = new ComboBox();
                    extCombo.ItemsSource = Restrictions.ItemsSource;
                    extCombo.SelectedItem = RestrictionType.GetRestrictionName((Ref_Restriction_Type)disType.ID_RESTRICTION.Value);
                    disType.ID_RESTRICTION.ExtendedObject = extCombo;
                    CheckBox extCheck = new CheckBox() { IsChecked = disType.IsOnlyForEmployee.Value, Margin = new Thickness(35, 4, 0, 0) };
                    disType.IsOnlyForEmployee.ExtendedObject = extCheck;

                    BTN_Entity setRestriction = new BTN_Entity(disType, null, "Set Restriction");

                    List<GridInfo> headerInfos = new List<GridInfo>();
                    headerInfos.Add(new GridInfo() { Component = setRestriction });

                    GridEntityInfo info = new GridEntityInfo()
                    {
                        Entity = disType,
                        ExternalInfo = headerInfos,
                        FieldUpdatorWithComboBox = UpdateRestriction,
                        RemoveHandler = RemoveDiscountType
                    };

                    Grid_Entity gdEn = new Grid_Entity(info);
                    aPanel.Children.Add(gdEn.Rendering());
                }
            }
        }

        private void RemoveDiscountType(object aSender, object anInfo, object entityInfo, RoutedEventArgs e)
        {
            Rendering();
        }

        private void UpdateRestriction(DalField aField, ComboBox aComboBox)
        {
            aField.ValueAsString = ((int)RestrictionType.GetType(aComboBox.SelectedItem.ToString())).ToString();
        }

        private void CreateAction(object sender, RoutedEventArgs e)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Discount_Type newDiscountType = new DAL_EN_Discount_Type();
                int id;
                if (int.TryParse(IDInputBlock.Text, out id))
                {
                    newDiscountType.ID.Value = id;
                }
                newDiscountType.NAME.Value = NameInputBlock.Text;
                double rate;
                if (double.TryParse(RateInputBlock.Text, out rate))
                {
                    newDiscountType.RATE.Value = rate;
                }
                newDiscountType.ID_RESTRICTION.Value = (int)RestrictionType.GetType(Restrictions.SelectedItem.ToString());
                newDiscountType.IsOnlyForEmployee.Value = IsOnlyEmp.IsChecked.Value;

                harness.Insert(newDiscountType);
            }
            Rendering();
        }

        public ScrollViewer Rendering()
        {
            DecorateRestriction();
            RenderingDiscountTyes(fFrame);
            GenMenuInputs(fFrame, "Create Discount", CreateAction, ref IDInputBlock, ref NameInputBlock, ref RateInputBlock, ref Restrictions, ref IsOnlyEmp);

            return fContentScrol;
        }
    }
}
