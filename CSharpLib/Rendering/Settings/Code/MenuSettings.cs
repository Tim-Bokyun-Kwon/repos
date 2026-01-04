using M3.Dal.Entity;
using M3.Dal.Fields;
using M3.Dal.Harness;
using M3.Delivery.Base;
using M3.Ordering.StoreCredit;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using M3.WebApiClient;
using Newtonsoft.Json;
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
    public class MenuSettings
    {
        private ScrollViewer fContentScrol;
        private StackPanel fFrame;
        private StackPanel fDetailsPnl;
        private ComboBox fSections;
        private StackPanel fSubPanel;
        private Grid m_managementContentPanel;

        public MenuSettings(StackPanel aDetailsPnl, Grid managementContentPanel)
        {
            fContentScrol = new ScrollViewer();
            fFrame = new StackPanel();
            fContentScrol.Content = fFrame;
            fDetailsPnl = aDetailsPnl;
            m_managementContentPanel = managementContentPanel;
        }

        private const string SECTION_CATEGORY = "Category";
        private const string SECTION_MENU = "Menu";


        public ScrollViewer Rendering()
        {
            fSections = new ComboBox();
            fSections.IsEditable = true;
            fSections.Height = 30;
            fSections.FontSize = 20;
            fSections.ItemsSource = new List<string> { SECTION_CATEGORY, SECTION_MENU };
            fSections.SelectionChanged += Selection_Changed;

            List<GridInfo> sectionInfos = new List<GridInfo>();
            sectionInfos.Add(new GridInfo() { Component = fSections });

            fFrame.Children.Add(Gen_Grid.RenderGrid(sectionInfos));
            fFrame.Children.Add(Gen_Grid.GenEmptyRow(20));

            fSubPanel = new StackPanel();
            fFrame.Children.Add(fSubPanel);

            return fContentScrol;
        }

        private Dictionary<string, DAL_EN_MenuCategory> fAllCategory;
        private Dictionary<string, DAL_EN_MenuCategory> AllCategory
        {
            get
            {
                if (fAllCategory == null)
                {
                    using (DalHarness harness = new DalHarness())
                    {
                        DAL_EN_MenuCategory catEmpty = new DAL_EN_MenuCategory();
                        List<DalEntity> allCategory = harness.ReadEntities(new DAL_EN_MenuCategory());
                        fAllCategory = allCategory.ToDictionary(x => x.Fields[catEmpty.CAT_DESC.FieldName].ValueAsString, x => x as DAL_EN_MenuCategory);
                    }
                }
                return fAllCategory;
            }
        }

        private TextBox cateogoryInputblock;
        private int MaxCatId = 0;
        private void RenderingCategorySetting(StackPanel aPanel)
        {
            aPanel.Children.Clear();
            foreach (DAL_EN_MenuCategory catName in AllCategory.Values)
            {
                List<GridInfo> catInfo = new List<GridInfo>();
                TextBlock catblock = new TextBlock() { Text = catName.CAT_DESC.Value, IsEnabled = false, FontSize = 13 };
                catInfo.Add(new GridInfo() { Component = catblock, Width = 3 });
                catInfo.Add(new GridInfo() { Component = new BTN_EntityRemove(catName, CategoryRemove_Click) });
                aPanel.Children.Add(Gen_Grid.RenderGrid(catInfo));
                if (MaxCatId < catName.CAT_ID.Value)
                {
                    MaxCatId = catName.CAT_ID.Value;
                }
            }

            aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));

            List<GridInfo> categoryInput = new List<GridInfo>();
            TextBlock nameblock = new TextBlock() { Text = "Category Name:", IsEnabled = false, FontSize = 13 };
            cateogoryInputblock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            Button addbtn = new Button() { Content = "Add" };
            addbtn.Click += CategoryAdd_Click;
            categoryInput.Add(new GridInfo() { Component = nameblock });
            categoryInput.Add(new GridInfo() { Component = cateogoryInputblock, Width = 3 });
            categoryInput.Add(new GridInfo() { Component = addbtn });

            Grid cat = Gen_Grid.RenderGrid(categoryInput);
            aPanel.Children.Add(cat);
        }

        private void CategoryRemove_Click(object aSender, RoutedEventArgs e)
        {
            BTN_EntityRemove btnRemove = aSender as BTN_EntityRemove;
            if (btnRemove != null)
            {
                DAL_EN_MenuCategory catEmpty = new DAL_EN_MenuCategory();
                AllCategory.Remove(btnRemove.Entity.Fields[catEmpty.CAT_DESC.FieldName].ValueAsString);
                MaxCatId = 0;
            }
            MenuItemBuilder.ClearMenuItemsCached();

            RenderingCategorySetting(fSubPanel);
        }

        private void CategoryAdd_Click(object aSender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(cateogoryInputblock.Text) || AllCategory.ContainsKey(cateogoryInputblock.Text))
            {
                cateogoryInputblock.BorderBrush = new SolidColorBrush(Colors.Red);
                return;
            }

            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_MenuCategory catnew = new DAL_EN_MenuCategory();
                catnew.CAT_ID.Value = MaxCatId + 1;
                catnew.CAT_DESC.Value = cateogoryInputblock.Text;
                harness.Insert(catnew);
                AllCategory[catnew.CAT_DESC.Value] = catnew;
            }
            MaxCatId = 0;
            MenuItemBuilder.ClearMenuItemsCached();
            RenderingCategorySetting(fSubPanel);
        }

        private ComboBox fCatCmb;

        private StackPanel fMenuList;
        private void RenderingMenuSettings(StackPanel aPanel)
        {
            aPanel.Children.Clear();
            fCatCmb = new ComboBox();
            fCatCmb.IsEditable = true;
            fCatCmb.Height = 30;
            fCatCmb.FontSize = 20;
            fCatCmb.ItemsSource = AllCategory.Keys;
            fCatCmb.SelectionChanged += CatForMenu_Changed;

            List<GridInfo> sectionInfos = new List<GridInfo>();
            TextBlock nameblock = new TextBlock() { Text = "Menu Category:", IsEnabled = false, FontSize = 20 };
            sectionInfos.Add(new GridInfo() { Component = nameblock });
            sectionInfos.Add(new GridInfo() { Component = fCatCmb, Width = 3 });

            aPanel.Children.Add(Gen_Grid.RenderGrid(sectionInfos));
            aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));
            fMenuList = new StackPanel();
            aPanel.Children.Add(fMenuList);
        }

        private void RenderingMenuList(StackPanel aPanel, DAL_EN_MenuCategory aCategory)
        {
            using (DalHarness harness = new DalHarness())
            {
                aPanel.Children.Clear();
                DAL_EN_Menu menuEmtpy = new DAL_EN_Menu();
                List<FilterOption> filters = new List<FilterOption>();
                FilterOption idCat = new FilterOption();
                idCat.Field = menuEmtpy.ID_CAT;
                idCat.Field.ValueAsString = aCategory.PKEY.ValueAsString;
                idCat.OPBefore = FieldOperator.And;
                idCat.Operator = FieldOperator.Equal;
                filters.Add(idCat);
                List<DalEntity> menuList = harness.ReadEntities(menuEmtpy, filters);
                List<DeliveryBase> del = null;
                //GenMenuHeaders(aPanel, true, del);
                bool showHeader = true;
                foreach (DalEntity en in menuList)
                {
                    DAL_EN_Menu menu = en as DAL_EN_Menu;
                    menu.PKEY.IsVisible = false;
                    menu.IMAGE_ID.IsVisible = false;
                    menu.ID_CAT.IsVisible = false;
                    menu.IsActive.IsVisible = false;
                    menu.IsSoldOut.IsVisible = false;
                    menu.ID_Store.IsVisible = false;
                    menu.DESCRIPTION.IsVisible = false;

                    List<GridInfo> headerInfos = new List<GridInfo>();
                    if (aCategory.CAT_ID.Value != StoreCreditManager.STORE_CREDIT_MENU_CATEGORY)
                    {
                        del = GetDeliveryTypes();
                        SetupDelievery(harness, del, menu);
                    }

                    headerInfos.Add(new GridInfo() { Component = new BTN_Entity(menu, SetOnline_Click, "Set Online") });
                    headerInfos.Add(new GridInfo() { Component = new BTN_Entity(menu, SetAddOn_Click, "Set Add-On") });
                    GridEntityInfo info = new GridEntityInfo()
                    {
                        Entity = menu,
                        UpdateHandler = UpdateDelivery_Click,
                        RemoveHandler = MenuRemove_Click,
                        ExternalInfo = headerInfos
                    };
                    Grid_Entity gdEn = new Grid_Entity(info);
                    if (showHeader)
                    {
                        aPanel.Children.Add(gdEn.RenderHeader());
                        showHeader = false;
                    }

                    Grid menuGrid = gdEn.Rendering();
                    aPanel.Children.Add(menuGrid);
                }

                aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));

                GenMenuInputs(aPanel, "Create Menu", MenuAdd_Click, null, ref MenuNameInputBlock, ref MenuDescInputBlock, ref MenuPriceInputBlock, del);
            }

            void SetupDelievery(DalHarness harness, List<DeliveryBase> del, DAL_EN_Menu menu)
            {
                DAL_EN_Delivery_Price delPrice = new DAL_EN_Delivery_Price() { ParentKey = menu.Key };
                List<DalEntity> deliveryPrices = harness.ReadEntities(delPrice);
                Dictionary<int, DAL_EN_Delivery_Price> delPriceLookup = new Dictionary<int, DAL_EN_Delivery_Price>();
                foreach (var delivery in deliveryPrices)
                {
                    delPriceLookup[Convert.ToInt32(delivery.Fields[delPrice.DeliveryType.FieldName].ValueAsString)] = delivery as DAL_EN_Delivery_Price;
                }
                foreach (DeliveryBase delType in del)
                {
                    if (delType.TypeValue == 100)//Delivery_WebOnline.CONST_TYPE_VALUE = 100
                        continue;

                    DalField_String delField = new DalField_String(delType.ToString());
                    delField.IsVisible = true;
                    if (delPriceLookup.ContainsKey(delType.TypeValue))
                    {
                        delField.ValueAsString = delPriceLookup[delType.TypeValue].PRICE.ValueAsString;
                    }
                    else
                    {
                        delField.ValueAsString = string.Empty;
                    }
                    menu.Fields.Add(delType.ToString(), delField);
                }
            }
        }

        private List<DeliveryBase> GetDeliveryTypes()
        {
            List<DeliveryBase> del = new List<DeliveryBase>();
            foreach (string delname in DeliveryManager.GetAllKeys())
            {
                del.Add(DeliveryManager.GetDelivery(delname));
            }

            return del;
        }

        private TextBox MenuNameInputBlock;
        private TextBox MenuDescInputBlock;
        private TextBox MenuPriceInputBlock;
        private Dictionary<int, TextBox> fMenuDelievery;

        private void GenMenuInputs(StackPanel aPanel, string aBtnName, RoutedEventHandler aCreateHandler, RoutedEventHandler aCreateHandlerForAll, ref TextBox aName, ref TextBox aDesc, ref TextBox aPrice, List<DeliveryBase> aDelievery = null)
        {
            List<GridInfo> nameInfos = new List<GridInfo>();
            TextBlock nameblock = new TextBlock() { Text = "Name:", IsEnabled = false, FontSize = 13 };
            aName = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            nameInfos.Add(new GridInfo() { Component = nameblock });
            nameInfos.Add(new GridInfo() { Component = aName, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(nameInfos));

            List<GridInfo> descInfos = new List<GridInfo>();
            TextBlock SINblock = new TextBlock() { Text = "Description:", IsEnabled = false, FontSize = 13 };
            aDesc = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            descInfos.Add(new GridInfo() { Component = SINblock });
            descInfos.Add(new GridInfo() { Component = aDesc, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(descInfos));

            List<GridInfo> priceInfos = new List<GridInfo>();
            TextBlock Contactblock = new TextBlock() { Text = "Price:", IsEnabled = false, FontSize = 13 };
            aPrice = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            priceInfos.Add(new GridInfo() { Component = Contactblock });
            priceInfos.Add(new GridInfo() { Component = aPrice, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(priceInfos));

            if (aDelievery != null)
            {
                foreach (DeliveryBase delType in aDelievery)
                {
                    if (fMenuDelievery == null)
                    {
                        fMenuDelievery = new Dictionary<int, TextBox>();
                    }

                    List<GridInfo> delpriceInfos = new List<GridInfo>();
                    TextBlock delpriceblock = new TextBlock() { Text = delType.ToString(), IsEnabled = false, FontSize = 13 };
                    fMenuDelievery[delType.TypeValue] = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
                    delpriceInfos.Add(new GridInfo() { Component = delpriceblock });
                    delpriceInfos.Add(new GridInfo() { Component = fMenuDelievery[delType.TypeValue], Width = 3 });
                    aPanel.Children.Add(Gen_Grid.RenderGrid(delpriceInfos));
                }
            }

            Button CreateBTN = new Button() { Content = aBtnName, FontSize = 20 };
            CreateBTN.Click += aCreateHandler;

            List<GridInfo> btnInfos = new List<GridInfo>();
            btnInfos.Add(new GridInfo() { Component = CreateBTN, Width = 1 });
            if (aCreateHandlerForAll != null)
            {
                Button CreateAllBtn = new Button() { Content = aBtnName + " All", FontSize = 20 };
                CreateAllBtn.Click += aCreateHandlerForAll;
                btnInfos.Add(new GridInfo() { Component = CreateAllBtn, Width = 1 });
            }
            btnInfos.Add(new GridInfo() { Component = new TextBlock(), Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(btnInfos));
        }

        private void MenuAdd_Click(object aSender, RoutedEventArgs e)
        {
            double price;
            if (double.TryParse(MenuPriceInputBlock.Text, out price) && !string.IsNullOrEmpty(MenuNameInputBlock.Text) && !string.IsNullOrEmpty(MenuDescInputBlock.Text))
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_Menu newMenu = new DAL_EN_Menu();
                    newMenu.NAME.Value = MenuNameInputBlock.Text;
                    newMenu.DESCRIPTION.Value = MenuDescInputBlock.Text;
                    newMenu.PRICE.Value = price;
                    newMenu.ID_CAT.Value = AllCategory[fCatCmb.SelectedItem.ToString()].PKEY.Value;

                    harness.Insert(newMenu);

                    if (fMenuDelievery != null)
                    {
                        foreach (KeyValuePair<int, TextBox> del in fMenuDelievery)
                        {
                            DAL_EN_Delivery_Price delPrice = new DAL_EN_Delivery_Price();
                            delPrice.ID_Menu.Value = newMenu.PKEY.Value;
                            delPrice.DeliveryType.Value = del.Key;
                            if (double.TryParse(del.Value.Text, out price))
                            {
                                delPrice.PRICE.Value = price;
                            }
                            harness.Insert(delPrice);
                        }
                    }
                }
            }

            RenderingMenuList(fMenuList, AllCategory[fCatCmb.SelectedItem.ToString()]);
        }


        private void UpdateDelivery_Click(object aSender, object anInfo, object entityInfo, RoutedEventArgs e)
        {
            BTN_Entity btnEn = aSender as BTN_Entity;
            Dictionary<string, Control> inputLookup = anInfo as Dictionary<string, Control>;
            if (btnEn != null)
            {
                using (DalHarness harness = new DalHarness())
                {
                    DalEntity entity = btnEn.Entity;
                    List<DeliveryBase> delTypes = GetDeliveryTypes();
                    foreach (DeliveryBase deltype in delTypes)
                    {
                        DAL_EN_Delivery_Price delPrice = new DAL_EN_Delivery_Price() { ParentKey = entity.Key };
                        FilterOption filter = new FilterOption() { Field = delPrice.DeliveryType };
                        filter.Field.ValueAsString = (deltype.TypeValue).ToString();

                        TextBox textBox = inputLookup.ContainsKey(deltype.ToString()) ? inputLookup[deltype.ToString()] as TextBox : new TextBox();
                        harness.Read(delPrice, new List<FilterOption>() { filter });
                        if (delPrice.Key != DalConst.KEY_UNDEFINED)
                        {
                            delPrice.PRICE.ValueAsString = textBox.Text;
                            harness.Update(delPrice);
                        }
                        else
                        {
                            delPrice.ID_Menu.Value = entity.Key;
                            delPrice.PRICE.ValueAsString = textBox.Text;
                            harness.Insert(delPrice);
                        }
                        entity.Fields.Remove(deltype.ToString());
                    }
                }

                MenuItemBuilder.ClearMenuItemsCached();
            }
        }

        //private void MenuRemove_Click(object aSender, RoutedEventArgs e)
        //{
        //  //BTN_EntityRemove btnRemove = aSender as BTN_EntityRemove;

        //  MenuItemBuilder.ClearMenuItemsCached();
        //  RenderingMenuList(fMenuList, AllCategory[fCatCmb.SelectedItem.ToString()]);
        //}

        private async Task RemoveAction(object entityInfo)
        {
            GridEntityInfo info = entityInfo as GridEntityInfo;

            WebApiClient_Manager clientManager = new WebApiClient_Manager();
            string ip = await clientManager.GetStoreIpaddress();
            if (!string.IsNullOrEmpty(ip))
            {
                DalWebEntity_Manager dalWebEntity_Manager = new DalWebEntity_Manager();
                var webEntityData = await dalWebEntity_Manager.GetEntity(info.Entity.TableName, info.Entity.Key);
                if (!string.IsNullOrEmpty(webEntityData))
                {
                    bool result = await dalWebEntity_Manager.DeleteEntity(info.Entity.TableName, info.Entity.Key);
                    if (!result)
                    {
                        string msg = "The record has not been deleted from web server. It cannot be deleted at the moment. Please check Web Server.";
                        ReversRemoveAction(info,msg);
                    }
                }
            }
            else
            {
                string msg = "Web API server is down at the monent. It cannot be deleted. Please check Web Server.";
                ReversRemoveAction(info, msg);
            }
        }

        private void ReversRemoveAction(GridEntityInfo info, string msg)
        {
            var msgResult = MessageBox.Show(msg, "Error occurred.", MessageBoxButton.OK);
            if (msgResult == MessageBoxResult.OK)
            {
                using (DalHarness harness = new DalHarness())
                {
                    harness.Insert(info.Entity);
                }
            }
        }

        private async void MenuRemove_Click(object aSender, object anInfo, object entityInfo, RoutedEventArgs e)
        {
            await RemoveAction(entityInfo);

            MenuItemBuilder.ClearMenuItemsCached();
            RenderingMenuList(fMenuList, AllCategory[fCatCmb.SelectedItem.ToString()]);
        }

        private async void SubMenuRemove_Click(object aSender, object anInfo, object entityInfo, RoutedEventArgs e)
        {
            await RemoveAction(entityInfo);

            MenuItemBuilder.ClearMenuItemsCached();
            RenderingAddOnSettings(fDetailsPnl, fCurrentMenu);
        }


        //private void GenMenuHeaders(StackPanel aPanel, bool aShowAddOn, List<DeliveryBase> aDelivery = null)
        //{
        //  List<GridInfo> headerInfos = new List<GridInfo>();
        //  headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Name" } });
        //  headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Description" } });
        //  headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Price" } });
        //  if (aDelivery != null)
        //  {
        //    foreach (DeliveryBase delType in aDelivery)
        //    {
        //      headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = delType.ToString() } });
        //    }
        //  }

        //  headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty } });

        //  if (aShowAddOn)
        //  {
        //    headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty } });
        //  }

        //  aPanel.Children.Add(Gen_Grid.RenderGrid(headerInfos));
        //}

        private void CatForMenu_Changed(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            string cat = cmb.SelectedItem.ToString();
            if (AllCategory.ContainsKey(cat))
            {
                RenderingMenuList(fMenuList, AllCategory[cat]);
                RenderingAddOnSettings(fDetailsPnl, new DAL_EN_Menu());
            }
        }


        private DAL_EN_Menu fCurrentMenu;
        private void SetAddOn_Click(object aSender, RoutedEventArgs e)
        {
            BTN_Entity btn = aSender as BTN_Entity;
            if (btn != null)
            {
                fCurrentMenu = btn.Entity as DAL_EN_Menu;
                RenderingAddOnSettings(fDetailsPnl, fCurrentMenu);
            }
        }

        private void SetOnline_Click(object aSender, RoutedEventArgs e)
        {
            BTN_Entity btn = aSender as BTN_Entity;
            if (btn != null)
            {
                RenderingOnlineSettings(btn.Entity);
            }
        }

        //private class GenMenuInfo
        //{
        //  public StackPanel aPanel { get; set; }
        //  public string aBtnName { get; set; }
        //  public RoutedEventHandler aCreateHandler { get; set; }
        //  public TextBox aName { get; set; }
        //  public TextBox aDesc { get; set; }
        //  public TextBox aPrice { get; set; }
        //  public List<DeliveryBase> Delievery { get; set; }
        //}


        private TextBox SubMenuNameInputBlock;
        private TextBox SubMenuDescInputBlock;
        private TextBox SubMenuPriceInputBlock;
        private void RenderingAddOnSettings(StackPanel aPanel, DAL_EN_Menu aMenu)
        {
            aPanel.Children.Clear();
            if (aMenu == null || aMenu.Key == DalConst.KEY_UNDEFINED)
                return;

            List<GridInfo> menuInfos = new List<GridInfo>();
            menuInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Menu", FontSize = 20 } });
            menuInfos.Add(new GridInfo() { Component = new TextBlock() { Text = aMenu.NAME.Value, FontSize = 20 } });
            aPanel.Children.Add(Gen_Grid.RenderGrid(menuInfos));
            aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));

            //GenMenuHeaders(aPanel, false);

            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> subMenuList = harness.ReadEntities(new DAL_EN_Sub_Menu() { ParentKey = aMenu.Key });
                bool showHeader = true;
                foreach (DalEntity en in subMenuList)
                {
                    DAL_EN_Sub_Menu menu = en as DAL_EN_Sub_Menu;
                    menu.PKEY.IsVisible = false;
                    menu.ID_MENUE.IsVisible = false;
                    menu.IMAGE_ID.IsVisible = false;

                    //List<GridInfo> headerInfos = new List<GridInfo>();
                    //headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = menu.NAME.Value } });
                    //headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = menu.DESCRIPTION.Value } });
                    //headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = menu.PRICE.ValueAsString } });
                    //headerInfos.Add(new GridInfo() { Component = new BTN_EntityRemove(menu, rHarness, MenuRemove_Click) });

                    List<GridInfo> headerInfos = new List<GridInfo>();
                    headerInfos.Add(new GridInfo() { Component = new BTN_Entity(menu, SetOnline_Click, "Set Online") });
                    //aPanel.Children.Add(Gen_Grid.RenderGrid(headerInfos));
                    GridEntityInfo info = new GridEntityInfo()
                    {
                        Entity = menu,
                        RemoveHandler = SubMenuRemove_Click,
                        ExternalInfo = headerInfos,
                        UpdateHandler = Update_Click,
                    };
                    Grid_Entity gdEn = new Grid_Entity(info);
                    if (showHeader)
                    {
                        aPanel.Children.Add(gdEn.RenderHeader());
                        showHeader = false;
                    }
                    aPanel.Children.Add(gdEn.Rendering());
                }
            }
            aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));

            GenMenuInputs(aPanel, "Create Add-On", SubMenuAdd_Click, SubMenuAddAll_Click, ref SubMenuNameInputBlock, ref SubMenuDescInputBlock, ref SubMenuPriceInputBlock);
        }

        private async void RenderingOnlineSettings(DalEntity dalEntity)
        {
            OnlineSettingPanel onlineSettingPanel = new OnlineSettingPanel(dalEntity, m_managementContentPanel);
            await onlineSettingPanel.Render();
        }

        private void SubMenuAddAll_Click(object aSender, RoutedEventArgs e)
        {
            double price;
            if (double.TryParse(SubMenuPriceInputBlock.Text, out price) && !string.IsNullOrEmpty(SubMenuNameInputBlock.Text) && !string.IsNullOrEmpty(SubMenuDescInputBlock.Text))
            {
                using (DalHarness harness = new DalHarness())
                {
                    FilterOption option = new FilterOption() { Field = fCurrentMenu.ID_CAT, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                    List<DalEntity> allCatMenus = harness.ReadEntities(new DAL_EN_Menu(), new List<FilterOption>() { option });
                    foreach (DalEntity en in allCatMenus)
                    {
                        DAL_EN_Menu menu = en as DAL_EN_Menu;
                        DAL_EN_Sub_Menu newMenu = new DAL_EN_Sub_Menu();
                        newMenu.NAME.Value = SubMenuNameInputBlock.Text;
                        newMenu.DESCRIPTION.Value = SubMenuDescInputBlock.Text;
                        newMenu.PRICE.Value = price;
                        newMenu.ID_MENUE.Value = menu.PKEY.Value;

                        harness.Insert(newMenu);
                    }
                }
            }

            MenuItemBuilder.ClearMenuItemsCached();
            RenderingAddOnSettings(fDetailsPnl, fCurrentMenu);
        }

        private void SubMenuAdd_Click(object aSender, RoutedEventArgs e)
        {
            double price;
            if (double.TryParse(SubMenuPriceInputBlock.Text, out price) && !string.IsNullOrEmpty(SubMenuNameInputBlock.Text) && !string.IsNullOrEmpty(SubMenuDescInputBlock.Text))
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_Sub_Menu newMenu = new DAL_EN_Sub_Menu();
                    newMenu.NAME.Value = SubMenuNameInputBlock.Text;
                    newMenu.DESCRIPTION.Value = SubMenuDescInputBlock.Text;
                    newMenu.PRICE.Value = price;
                    newMenu.ID_MENUE.Value = fCurrentMenu.PKEY.Value;

                    harness.Insert(newMenu);
                }
            }

            MenuItemBuilder.ClearMenuItemsCached();
            RenderingAddOnSettings(fDetailsPnl, fCurrentMenu);
        }

        private void Update_Click(object aSender, object anInfo, object entityInfo, RoutedEventArgs e)
        {
            MenuItemBuilder.ClearMenuItemsCached();
        }
        private void Selection_Changed(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb != null && cmb.SelectedItem != null)
            {
                if (cmb.SelectedItem.ToString() == SECTION_CATEGORY)
                {
                    RenderingCategorySetting(fSubPanel);
                }
                else if (cmb.SelectedItem.ToString() == SECTION_MENU)
                {
                    RenderingMenuSettings(fSubPanel);
                }

                RenderingAddOnSettings(fDetailsPnl, new DAL_EN_Menu());
            }
        }
    }
}
