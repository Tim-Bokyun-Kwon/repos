using M3.Dal.Entity;
using M3.Management;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using M3.TextService;
using M3.WebApiClient;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.StoreCredit
{
    public class StoreCreditPanel : ManagementPanel
    {
        private StackPanel fSummaryContent;
        private StackPanel fDetailsContent;
        private KeyPadMode fAuthorizedLevel;

        public StoreCreditPanel(Window aMain, KeyPadMode authorizedLevel, RoutedEventHandler aDashboardHandler) : base(aMain, aDashboardHandler)
        {
            fSummaryContent = new StackPanel();
            fDetailsContent = new StackPanel();
            fAuthorizedLevel = authorizedLevel;
        }


        private void RenderSummaryPanel()
        {
            ManagementContentPanel.Children.Clear();
            fSummaryContent.Children.Clear();
            ManagementContentPanel.Children.Add(fSummaryContent);

            if (fAuthorizedLevel == KeyPadMode.Admin)
            {
                fSummaryContent.Children.Add(Gen_Grid.GenEmptyRow(20));
                RenderStoreCreditCreate(fSummaryContent);
            }
            fSummaryContent.Children.Add(Gen_Grid.GenEmptyRow(40));
            RenderStoreCreditDetails(fSummaryContent);

            //DAL_EN_Store_Credit scEn = new DAL_EN_Store_Credit();
            ////scEn = sc as DAL_EN_Store_Credit;
            //scEn.PKEY.IsVisible = false;
            //scEn.ID_RESTRICTION.IsVisible = false;

            //using (DalHarness harness = new DalHarness())
            //{
            //    GridEntityInfo info = new GridEntityInfo()
            //    {
            //        Entity = scEn
            //    };
            //    Grid_Entity storeCreditHeaderGrid = new Grid_Entity(info);
            //    fSummaryContent.Children.Add(storeCreditHeaderGrid.RenderHeader());
            //    //List<DalEntity> allSc = harness.ReadEntities(scEn);
            //    //foreach (DalEntity sc in allSc)
            //    //{
            //    //    GridEntityInfo eninfo = new GridEntityInfo();
            //    //    DAL_EN_Store_Credit scEntity = sc as DAL_EN_Store_Credit;

            //    //    DAL_EN_Users user = new DAL_EN_Users() { Key = scEntity.ID_USER.Value };
            //    //    harness.Read(user);
            //    //    user.CONTACT.IsVisible = true;
            //    //    scEntity.Fields[nameof(scEntity.ID_USER)] = user.CONTACT;
            //    //    scEntity.PKEY.IsVisible = false;
            //    //    scEntity.ID_RESTRICTION.IsVisible = false;
            //    //    scEntity.AMOUNT.IsVisible = true;
            //    //    scEntity.ISSUE_DATE.IsVisible = true;
            //    //    scEntity.EXPIRY_DATE.IsVisible = true;
            //    //    eninfo.Entity = scEntity;
            //    //    eninfo.RemoveHandler = RemoveHandler_Click;

            //    //    Grid_Entity storeCreditGrid = new Grid_Entity(eninfo);
            //    //    fSummaryContent.Children.Add(storeCreditGrid.Rendering());
            //    //    fSummaryContent.Children.Add(Gen_Grid.GenEmptyRow(10));
            //    //}
            //}
        }

        private void RenderDetailPanel()
        {

        }

        public override void DoRender()
        {
            RenderSummaryPanel();
        }

        private void RemoveHandler_Click(object aSender, object anInfo, RoutedEventArgs e)
        {
            DoRender();
        }

        private TextBox ContactInputBlock;
        private TextBox CommentsBlock;
        private TextBox ContactSearchInputBlock;
        private TextBox AmountInputBlock;
        private DatePicker ExpiryDate;
        private string message;
        private string searchMessage;
        private void RenderStoreCreditCreate(StackPanel aPanel)
        {
            List<GridInfo> nameInfos = new List<GridInfo>();
            TextBlock nameblock = new TextBlock() { Text = "Contact:", IsEnabled = false, FontSize = 13, Height = 20 };
            ContactInputBlock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            nameInfos.Add(new GridInfo() { Component = nameblock });
            nameInfos.Add(new GridInfo() { Component = ContactInputBlock, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(nameInfos));

            List<GridInfo> descInfos = new List<GridInfo>();
            TextBlock SINblock = new TextBlock() { Text = "Amount:", IsEnabled = false, FontSize = 13, Height = 20 };
            AmountInputBlock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            descInfos.Add(new GridInfo() { Component = SINblock, Height = 20 });
            descInfos.Add(new GridInfo() { Component = AmountInputBlock, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(descInfos));

            List<GridInfo> commentsInfos = new List<GridInfo>();
            TextBlock commetnsblock = new TextBlock() { Text = "Comments:", IsEnabled = false, FontSize = 13, Height = 20 };
            CommentsBlock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            commentsInfos.Add(new GridInfo() { Component = commetnsblock, Height = 20 });
            commentsInfos.Add(new GridInfo() { Component = CommentsBlock, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(commentsInfos));

            //List<GridInfo> priceInfos = new List<GridInfo>();
            //TextBlock Contactblock = new TextBlock() { Text = "Expire Date:", IsEnabled = false, FontSize = 13 };
            //ExpiryDate = new DatePicker();
            //ExpiryDate.LayoutTransform = new ScaleTransform(1.5, 1.5);
            //priceInfos.Add(new GridInfo() { Component = Contactblock });
            //priceInfos.Add(new GridInfo() { Component = ExpiryDate, Width = 3 });
            //aPanel.Children.Add(Gen_Grid.RenderGrid(priceInfos));

            fSummaryContent.Children.Add(Gen_Grid.GenEmptyRow(10));

            Button CreateBTN = new Button() { Content = "Register Store Credit", FontSize = 20 };
            CreateBTN.Click += RegStoreCredit_Click;

            List<GridInfo> btnInfos = new List<GridInfo>();
            btnInfos.Add(new GridInfo() { Component = CreateBTN, Width = 1 });
            btnInfos.Add(new GridInfo() { Component = new TextBlock() { Text = message, TextAlignment = TextAlignment.Center, FontSize = 15, VerticalAlignment = VerticalAlignment.Center }, Width = 2 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(btnInfos));
        }

        private List<List<string>> m_creditDetails = new List<List<string>>();
        private string m_currentBalance = string.Empty;
        private void RenderStoreCreditDetails(StackPanel aPanel)
        {
            List<GridInfo> nameInfos = new List<GridInfo>();
            TextBlock nameblock = new TextBlock() { Text = "Contact:", IsEnabled = false, FontSize = 13, Height = 20 };
            if (ContactSearchInputBlock != null)
            {
                ContactSearchInputBlock = new TextBox() { Text = ContactSearchInputBlock.Text, FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            }
            else
            {
                ContactSearchInputBlock = new TextBox() { FontSize = 13, Background = new SolidColorBrush(Colors.White) };
            }

            nameInfos.Add(new GridInfo() { Component = nameblock });
            nameInfos.Add(new GridInfo() { Component = ContactSearchInputBlock, Width = 3 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(nameInfos));

            aPanel.Children.Add(Gen_Grid.GenEmptyRow(10));
            Button CreateBTN = new Button() { Content = "Search Store Credit Details", FontSize = 20 };
            CreateBTN.Click += StoreCreditSearchDetails_Click;
            Button ClearBTN = new Button() { Content = "Clear", FontSize = 20 };
            ClearBTN.Click += Clear_Click;
            List<GridInfo> btnInfos = new List<GridInfo>();
            btnInfos.Add(new GridInfo() { Component = CreateBTN, Width = 1.5 });
            btnInfos.Add(new GridInfo() { Component = ClearBTN, Width = 0.5 });
            btnInfos.Add(new GridInfo() { Component = new TextBlock() { Text = searchMessage, TextAlignment = TextAlignment.Center, FontSize = 15, VerticalAlignment = VerticalAlignment.Center }, Width = 2 });
            aPanel.Children.Add(Gen_Grid.RenderGrid(btnInfos));
            if (m_creditDetails.Count > 0)
            {
                aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));

                List<GridInfo> ballanceInfos = new List<GridInfo>();
                TextBlock currentBalanceLabelblock = new TextBlock() { Text = "Current Balance:", IsEnabled = false, FontSize = 13, Height = 20 };
                TextBlock currentBalanceblock = new TextBlock() { Text = "$" + m_currentBalance, IsEnabled = false, FontSize = 13, Height = 20 };
                ballanceInfos.Add(new GridInfo() { Component = currentBalanceLabelblock });
                ballanceInfos.Add(new GridInfo() { Component = currentBalanceblock });
                aPanel.Children.Add(Gen_Grid.RenderGrid(ballanceInfos));

                aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));
                foreach (var item in m_creditDetails)
                {
                    List<GridInfo> dateInfos = new List<GridInfo>();
                    TextBlock dateblock = new TextBlock() { Text = item[0], IsEnabled = false, FontSize = 13, Height = 20 };
                    TextBlock amoutLabelblock = new TextBlock() { Text = "amount:", IsEnabled = false, FontSize = 13, Height = 20 };

                    TextBlock amountblock = new TextBlock() { Text = "$" + item[1], IsEnabled = false, FontSize = 13, Height = 20 };
                    TextBlock state = new TextBlock() { IsEnabled = false, FontSize = 13, Height = 20 };
                    TextBlock commentBlock = new TextBlock() { Text = item[2], IsEnabled = false, FontSize = 13, Height = 20 };
                    double amount = 0;
                    if (double.TryParse(item[1], out amount))
                    {
                        if (amount < 0)
                        {
                            amount *= -1;
                            state.Text = "Used";
                            dateblock.Background = new SolidColorBrush(Colors.LightPink);
                            state.Background = new SolidColorBrush(Colors.LightPink);
                            amountblock.Background = new SolidColorBrush(Colors.LightPink);
                            commentBlock.Background = new SolidColorBrush(Colors.LightPink);
                        }
                        else
                        {
                            state.Text = "Funded";
                            dateblock.Background = new SolidColorBrush(Colors.LightGreen);
                            state.Background = new SolidColorBrush(Colors.LightGreen);
                            amountblock.Background = new SolidColorBrush(Colors.LightGreen);
                            commentBlock.Background = new SolidColorBrush(Colors.LightGreen);
                        }
                    }

                    dateInfos.Add(new GridInfo() { Component = dateblock });
                    dateInfos.Add(new GridInfo() { Component = state });
                    dateInfos.Add(new GridInfo() { Component = amountblock });
                    dateInfos.Add(new GridInfo() { Component = commentBlock , Width = 1.5});
                    aPanel.Children.Add(Gen_Grid.RenderGrid(dateInfos));
                }
            }
        }


        private async void StoreCreditSearchDetails_Click(object aSender, RoutedEventArgs e)
        {
            DAL_EN_Users user = Helper_Users.GetUserByContactFromAPI(ContactSearchInputBlock.Text);
            if (user.Key == DalConst.KEY_UNDEFINED)
            {
                searchMessage = "Contact number is not existing in our system.";
            }
            WebApi_StoreCreditManager storeCreditManager = new WebApi_StoreCreditManager();
            m_currentBalance = await storeCreditManager.GetCurrentStoreCreditBalance(user.Key);
            m_creditDetails = await storeCreditManager.GetStoreCreditUseDetails(user.Key);
            DoRender();
        }

        private void Clear_Click(object aSender, RoutedEventArgs e)
        {
            m_creditDetails.Clear();
            searchMessage = string.Empty;
            ContactSearchInputBlock = null;
            DoRender();
        }

        private async void RegStoreCredit_Click(object aSender, RoutedEventArgs e)
        {
            if (!SMS.Vaildate(ContactInputBlock.Text))
            {
                message = $"Contact({ContactInputBlock.Text}) is invalid";
                DoRender();
                return;
            }

            message = string.Empty;
            DAL_EN_Users user = Helper_Users.GetUserByContactFromAPI(ContactInputBlock.Text);
            if (user.Key == DalConst.KEY_UNDEFINED)
            {
                user = Helper_Users.CreateUserFromAPIByContact(ContactInputBlock.Text);
            }

            if(user.Key == DalConst.KEY_UNDEFINED)
            {
                message = $"API Server is down. Cannot create user.";
                DoRender();
                return;
            }

            WebApi_StoreCreditManager storeCreditManager = new WebApi_StoreCreditManager();
            double amount = 0;
            if (double.TryParse(AmountInputBlock.Text, out amount))
            {
                string token = await storeCreditManager.GetStoreCreditToken(user.Key);

                bool result = await storeCreditManager.IssueStoreCredit(token, user.Key, amount, DalConst.KEY_UNDEFINED, CommentsBlock.Text);
                if (!result)
                {
                    message = $"Unexpected error has occurred. Store credit has not been issued.";
                    DoRender();
                    return;
                }
            }
            else
            {
                message = $"The amount({AmountInputBlock.Text}) is invalid.";
                DoRender();
            }

            message = $"The amount({AmountInputBlock.Text}) has been registered.";
            DoRender();
        }
    }
}
