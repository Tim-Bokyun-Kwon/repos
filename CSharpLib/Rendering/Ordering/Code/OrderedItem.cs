using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.Comments;
using M3.Ordering.StoreCredit;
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
    public class OrderedItem
    {
        public string OrderItemId
        {
            get { return Id; }
        }

        private string Id = string.Empty;
        public double Count = 1;
        public Grid OrderItemFrame { get; set; }
        private DAL_EN_Menu rMenu;
        private List<DAL_EN_Sub_Menu> fSelectedSubMenu;
        private TextBox NumCount;
        private TextBox Pricebox;
        public TextBox MenuName;
        private OD_List rOrderedListFrame;
        private Button fRemoveAll;
        private Grid fMenuInfo;
        private Grid functions;
        private Button m_addOn;

        public Button Comment;

        public double Price { get; set; }
        private List<DAL_EN_Sub_Menu> fAvailableSubMenus;
        public DAL_EN_Comments MenuComment;
        //public Border ItemBorder;

        public OrderedItem Clone()
        {
            OrderedItem itemNew = new OrderedItem(rOrderedListFrame, this.rMenu.Clone() as DAL_EN_Menu);
            itemNew.Id = this.Id;
            itemNew.Count = this.Count;
            itemNew.fSelectedSubMenu = new List<DAL_EN_Sub_Menu>();
            foreach (DAL_EN_Sub_Menu sMenu in fSelectedSubMenu)
            {
                itemNew.fSelectedSubMenu.Add(sMenu.Clone() as DAL_EN_Sub_Menu);
            }
            itemNew.Price = this.Price;
            itemNew.fAvailableSubMenus = this.fAvailableSubMenus;
            itemNew.MenuName = this.MenuName;
            itemNew.NumCount = this.NumCount;
            itemNew.Pricebox = this.Pricebox;
            itemNew.MenuComment = this.MenuComment;
            itemNew.fRemoveAll = this.fRemoveAll;
            itemNew.fMenuInfo = this.fMenuInfo;
            itemNew.functions = this.functions;

            return itemNew;
        }

        public OrderedItem(OD_List anOrderListFrame, DAL_EN_Menu aMenu)
        {
            fSelectedSubMenu = new List<DAL_EN_Sub_Menu>();
            Id = GetOrderedItemId(aMenu, fSelectedSubMenu, MenuComment);
            rMenu = aMenu;
            rOrderedListFrame = anOrderListFrame;
            fAvailableSubMenus = new List<DAL_EN_Sub_Menu>();
        }

        public OrderedItem(OD_List anOrderListFrame, DAL_EN_Menu aMenu, DAL_EN_Comments aComment)
        {
            fSelectedSubMenu = new List<DAL_EN_Sub_Menu>();
            MenuComment = aComment;
            Id = GetOrderedItemId(aMenu, fSelectedSubMenu, MenuComment);
            rMenu = aMenu;
            rOrderedListFrame = anOrderListFrame;
            fAvailableSubMenus = new List<DAL_EN_Sub_Menu>();
        }

        public DAL_EN_Menu Menu { get { return rMenu; } }
        public List<DAL_EN_Sub_Menu> SelectedSubMenu { get { return fSelectedSubMenu; } }


        public DAL_EN_Menu GetMenuOrdered()
        {
            return rMenu.Clone() as DAL_EN_Menu;
        }

        private List<DAL_EN_Sub_Menu> GetOrderedSubMenusCVlone()
        {
            List<DAL_EN_Sub_Menu> result = new List<DAL_EN_Sub_Menu>();
            foreach (DAL_EN_Sub_Menu subMenu in fSelectedSubMenu)
            {
                result.Add(subMenu.Clone() as DAL_EN_Sub_Menu);
            }

            return result;
        }

        public List<DAL_EN_Sub_Menu> GetOrderedSubMenus()
        {
            return GetOrderedSubMenusCVlone();
        }

        public string GetId()
        {
            return GetOrderedItemId(rMenu, fSelectedSubMenu, MenuComment);
        }

        public static string GetOrderedItemId(DAL_EN_Menu aMenu, List<DAL_EN_Sub_Menu> aSubMenus, DAL_EN_Comments aMenuComment)
        {
            return GetOrderedItemId(aMenu.PKEY.Value, aSubMenus, aMenuComment);
        }

        public static string GetOrderedItemId(int menuKey, List<DAL_EN_Sub_Menu> aSubMenus, DAL_EN_Comments aMenuComment)
        {
            string id = menuKey + "_" + (aSubMenus == null || aSubMenus.Count == 0 ? DalConst.KEY_UNDEFINED.ToString() : string.Join("_", aSubMenus.ConvertAll<int>(x => x.PKEY.Value)));
            if (HasMenuComment(aMenuComment))
            {
                id += "_" + aMenuComment.MESSAGE.Value.GetHashCode();
            }

            return id;
        }

        public void Render()
        {
            if (rMenu != null && rMenu.PKEY.Value != DalConst.KEY_UNDEFINED)
            {
                using (DalHarness harness = new DalHarness())
                {
                    List<DalEntity> subMenus = harness.ReadEntities(new DAL_EN_Sub_Menu() { ParentKey = rMenu.PKEY.Value }, null);
                    foreach (DalEntity sub in subMenus)
                    {
                        DAL_EN_Sub_Menu subMenu = sub as DAL_EN_Sub_Menu;
                        if (subMenu.IsActive.Value)
                        {
                            fAvailableSubMenus.Add(subMenu);
                        }
                    }
                }
            }

            OrderItemFrame = new Grid();

            ColumnDefinition menuInfoCol = new ColumnDefinition();
            menuInfoCol.Width = new GridLength(2, GridUnitType.Star);

            ColumnDefinition funcCol = new ColumnDefinition();
            funcCol.Width = new GridLength(2, GridUnitType.Star);

            OrderItemFrame.ColumnDefinitions.Add(menuInfoCol);
            OrderItemFrame.ColumnDefinitions.Add(funcCol);

            GenMenuInfo();

            Grid.SetRow(fMenuInfo, 0);
            Grid.SetColumn(fMenuInfo, 0);
            OrderItemFrame.Children.Add(fMenuInfo);

            functions = GenFunctions();
            //ListBox bx = new ListBox();
            //bx.Items.Add(functions);


            Grid.SetRow(functions, 0);
            Grid.SetColumn(functions, 1);
            OrderItemFrame.Children.Add(functions);
        }

        private void GenMenuInfo()
        {
            fMenuInfo = new Grid();
            //ItemBorder.Child = OrderItemFrame;

            ColumnDefinition CountCol = new ColumnDefinition();
            CountCol.Width = new GridLength(1, GridUnitType.Star);

            ColumnDefinition MenuNameCol = new ColumnDefinition();
            MenuNameCol.Width = new GridLength(4, GridUnitType.Star);

            ColumnDefinition priceCol = new ColumnDefinition();
            priceCol.Width = new GridLength(2, GridUnitType.Star);

            ColumnDefinition funcClm = new ColumnDefinition();
            priceCol.Width = new GridLength(2, GridUnitType.Star);

            fMenuInfo.ColumnDefinitions.Add(CountCol);
            fMenuInfo.ColumnDefinitions.Add(MenuNameCol);
            fMenuInfo.ColumnDefinitions.Add(priceCol);

            RowDefinition gridRow1 = new RowDefinition();
            gridRow1.Height = new GridLength(45);

            fMenuInfo.RowDefinitions.Add(gridRow1);

            //order count
            NumCount = new TextBox() { Text = Count.ToString(), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, FontSize = 20, BorderThickness = new Thickness(0) };
            Grid.SetRow(NumCount, 0);
            Grid.SetColumn(NumCount, 0);
            fMenuInfo.Children.Add(NumCount);

            //order name
            //ScrollViewer scView = new ScrollViewer();
            MenuName = new TextBox() { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, FontSize = 15, BorderThickness = new Thickness(0) };
            MenuName.Text = rMenu.NAME.Value;
            if (fSelectedSubMenu.Count > 0)
            {
                MenuName.Text += string.Join("\n", fSelectedSubMenu.ConvertAll<string>(x => "-" + x.NAME.Value));
                MenuName.FontSize = 15 - fSelectedSubMenu.Count;
            }
            //scView.Content = MenuName;

            Grid.SetRow(MenuName, 0);
            Grid.SetColumn(MenuName, 1);
            fMenuInfo.Children.Add(MenuName);

            //price
            Pricebox = new TextBox() { Text = CalculatePrice(rMenu, fSelectedSubMenu), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center, FontSize = 20, BorderThickness = new Thickness(0) };
            Grid.SetRow(Pricebox, 0);
            Grid.SetColumn(Pricebox, 2);
            fMenuInfo.Children.Add(Pricebox);
        }


        private Button CreateCommentBTN()
        {
            string commentName = GetCommentDisplay();
            Button localComment = new Button() { Content = commentName, Margin = FuncMargin, Background = new SolidColorBrush(Colors.LightGreen), Style = Application.Current.Resources["MenuCatRoundButton"] as Style };
            localComment.Click += Comment_Click;

            return localComment;
        }


        private Thickness FuncMargin = new Thickness(2, 0, 0, 5);

        private Grid GenFunctions()
        {
            List<GridInfo> gridInfo = new List<GridInfo>();

            Button remove = new Button();
            remove.Content = "Remove";
            remove.Margin = FuncMargin;
            remove.Click += RemoveOrderedItem;
            remove.Background = new SolidColorBrush(Colors.LightPink);
            remove.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            gridInfo.Add(new GridInfo() { Component = remove });


            m_addOn = new Button();
            m_addOn.Content = "Add On";
            m_addOn.Margin = FuncMargin;
            m_addOn.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
            if (StoreCreditManager.IsStoreCreditCategory(rMenu.ID_CAT.Value))
            {
                m_addOn.Background = new SolidColorBrush(Colors.Red);
            }
            else
            {
                m_addOn.Background = new SolidColorBrush(Colors.LightCyan);
            }
            m_addOn.Click += ShowSubMenu;

            Comment = CreateCommentBTN();
            gridInfo.Add(new GridInfo() { Component = Comment });


            gridInfo.Add(new GridInfo() { Component = m_addOn });
            functions = Gen_Grid.RenderGrid(gridInfo);
            AddRemoveAll();

            return functions;
        }

        private static bool HasMenuComment(DAL_EN_Comments aMenuComment)
        {
            return aMenuComment != null && !string.IsNullOrEmpty(aMenuComment.MESSAGE.Value);
        }

        private string GetCommentDisplay()
        {
            string menuId = GetOrderedItemId(rMenu, fSelectedSubMenu, MenuComment);
            string commentName = HasMenuComment(MenuComment) ? "** " : "";
            commentName += "Comment";

            return commentName;
        }

        public void UpdateCommentButton()
        {
            string commentName = GetCommentDisplay();
            if (Comment == null)
            {
                Comment = CreateCommentBTN();
            }
            Comment.Content = commentName;
        }

        private void Comment_Click(object sender, RoutedEventArgs e)
        {
            CommentsPanel comments = new CommentsPanel(rOrderedListFrame.Main, rOrderedListFrame, this, DAL_EN_Order_Item.ThemeId);
            comments.Render();
        }

        private void ShowSubMenu(object sender, RoutedEventArgs e)
        {
            Popup subMenuwin = new Popup();
            subMenuwin.Width = 600;
            subMenuwin.Height = 600;
            subMenuwin.VerticalOffset = rOrderedListFrame.Main.Top + rOrderedListFrame.Main.Height / 2 - subMenuwin.Height / 2;
            subMenuwin.HorizontalOffset = rOrderedListFrame.Main.Left + rOrderedListFrame.Main.Width / 2 - subMenuwin.Width / 2;
            subMenuwin.Placement = PlacementMode.RelativePoint;
            rOrderedListFrame.Main.IsEnabled = false;
            SubMenuPanel subPnl = new SubMenuPanel(fAvailableSubMenus, fSelectedSubMenu, subMenuwin, this);
            subPnl.Render();
        }

        public void ActivateMain()
        {
            rOrderedListFrame.Main.IsEnabled = true;
        }

        public void UpdateSubMenus(List<DAL_EN_Sub_Menu> aSubMenus)
        {
            if (aSubMenus == null || aSubMenus.Count == 0)
                return;

            fSelectedSubMenu.Clear();
            fSelectedSubMenu.AddRange(aSubMenus);
            DoUpdateSubMenus(fSelectedSubMenu);
        }

        public void UpdateSubMenus(List<CHK_SubMenuItem> aSelectedSubMenus)
        {
            fSelectedSubMenu.Clear();

            foreach (CHK_SubMenuItem subMenu in aSelectedSubMenus)
            {
                fSelectedSubMenu.Add(subMenu.SubMenu);
            }
            DoUpdateSubMenus(fSelectedSubMenu);
        }

        private void DoUpdateSubMenus(List<DAL_EN_Sub_Menu> aSelectedSubMenu)
        {
            if (aSelectedSubMenu.Count > 0 && m_addOn != null)
            {
                m_addOn.Background = new SolidColorBrush(Colors.LightCyan);
            }

            aSelectedSubMenu.Sort((T1, T2) => T1.PKEY.Value.CompareTo(T2.PKEY.Value));
            string newId = GetOrderedItemId(rMenu, aSelectedSubMenu, MenuComment);
            if (rOrderedListFrame != null)
            {
                rOrderedListFrame.OrderedItems.Remove(Id);
                if (rOrderedListFrame.OrderedItems.ContainsKey(newId))
                {
                    OrderedItem oItem = rOrderedListFrame.OrderedItems[newId];
                    oItem.Count += Count;
                    oItem.Update();

                    //remove itself
                    RemoveAllOrderedItem(null, null);
                }
                else
                {
                    Id = newId;
                    rOrderedListFrame.OrderedItems[Id] = this;
                }

                Update();
            }

        }


        public void UpdateComment(DAL_EN_Comments aComment)
        {
            MenuComment = aComment;
            UpdateCommentButton();
            string newId = GetId();
            if (rOrderedListFrame.OrderedItems.ContainsKey(Id))
            {
                if (rOrderedListFrame.OrderedItems.ContainsKey(newId))
                {
                    OrderedItem currentItem = rOrderedListFrame.OrderedItems[Id];
                    rOrderedListFrame.OrderedItems[newId].Count += currentItem.Count;
                    rOrderedListFrame.OrderedItems[newId].Update();
                    RemoveAllOrderedItem(null, null);
                }
                else
                {
                    rOrderedListFrame.OrderedItems.Remove(Id);
                    rOrderedListFrame.OrderedItems[newId] = this;
                }
                Id = newId;
            }
        }

        private void AddRemoveAll()
        {

            if (Count > 1 && fRemoveAll == null)
            {
                fRemoveAll = new Button();
                fRemoveAll.Content = "Remove All";
                fRemoveAll.Background = new SolidColorBrush(Colors.LightSalmon);
                fRemoveAll.Margin = FuncMargin;
                fRemoveAll.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
                fRemoveAll.Click += RemoveAllOrderedItem;

                ColumnDefinition removeAllClm = new ColumnDefinition();
                removeAllClm.Width = new GridLength(1, GridUnitType.Star);
                functions.ColumnDefinitions.Add(removeAllClm);

                Grid.SetRow(fRemoveAll, 0);
                Grid.SetColumn(fRemoveAll, 3);
                functions.Children.Add(fRemoveAll);
            }
        }

        private void UpdateMenuName()
        {
            MenuName.Text = rMenu.NAME.Value;
            if (fSelectedSubMenu.Count > 0)
            {
                MenuName.Text += "\n" + string.Join("\n", fSelectedSubMenu.ConvertAll<string>(x => "- " + x.NAME.Value));
                MenuName.FontSize = 15 - (fSelectedSubMenu.Count * 1.5);
            }
        }

        public void Update()
        {
            NumCount.Text = Count.ToString();
            Pricebox.Text = CalculatePrice(rMenu, fSelectedSubMenu);
            UpdateMenuName();
            AddRemoveAll();
            rOrderedListFrame.CalcTotal();
        }

        public string GetPriceByCalc()
        {
            return CalculatePrice(rMenu, fSelectedSubMenu);
        }


        private string CalculatePrice(DAL_EN_Menu aMenu, List<DAL_EN_Sub_Menu> aSubMenus)
        {
            double localPrice = 0;
            if (!StoreCreditManager.IsStoreCreditCategory(aMenu.ID_CAT.Value))
            {
                foreach (DAL_EN_Sub_Menu subMenu in aSubMenus)
                {
                    localPrice += subMenu.PRICE.Value;
                }
            }

            Price = Math.Round(Count * (aMenu.PRICE.Value + localPrice), 2, MidpointRounding.ToEven);
            return "$ " + Price.ToString("0.##");
        }

        private void RemoveOrderedItem(object sender, RoutedEventArgs e)
        {
            Count--;
            if (Count > 0)
            {
                NumCount.Text = Count.ToString();
                Pricebox.Text = CalculatePrice(rMenu, fSelectedSubMenu);
                rOrderedListFrame.CalcTotal();
            }
            else
            {
                RemoveAllOrderedItem(null, null);
            }
        }

        private void RemoveAllOrderedItem(object sender, RoutedEventArgs e)
        {
            rOrderedListFrame.fOrderedListPanel.Children.Remove(OrderItemFrame);
            rOrderedListFrame.OrderedItems.Remove(Id);
            rOrderedListFrame.CalcTotal();
        }

        public bool Validate()
        {
            if (StoreCreditManager.IsStoreCreditCategory(rMenu.ID_CAT.Value))
            {
                if (string.IsNullOrEmpty(rOrderedListFrame.CurrentOrderDetails.ID_USER.ValueAsString))
                    return false;

                return fSelectedSubMenu.Count > 0;
            }

            return true;
        }
    }
}
