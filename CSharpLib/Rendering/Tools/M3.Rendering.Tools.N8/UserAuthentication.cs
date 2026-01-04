using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Rendering.Ordering;
using M3.TextService;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace M3.Rendering.Tools
{
    public class UserAuthentication : UserRegisterLookupPanel
    {
        private string fAuthCode = string.Empty;
        private RoutedEventHandler rFinishHandle;
        private Button finish;
        private DAL_EN_Users fCurrentUser;
        private DAL_EN_OrderDetails rOrderDetails;
        private double fStoreCredit = 0;
        private double fRequestAmount = 0;
        private TextBox balance;
        private Grid RqContent;
        private Grid STAfterContent;
        private TextBox rqstAmount;
        private TextBox STAmountAfter;
        private string fUserContactNumber = string.Empty;

        private string StoreCredit_SendCode = "Send Code";
        private string StoreCredit_Verify_Contact = "Verify Contact Number";
        private string StoreCredit_VerifyCode = "Verify Code";

        public UserAuthentication(RoutedEventHandler aFinish, RoutedEventHandler aCancel, DAL_EN_OrderDetails anOrderDetails) : base(aFinish, aCancel, anOrderDetails)
        {
            rFinishHandle = aFinish;
            rOrderDetails = anOrderDetails;
            if (anOrderDetails.ID_USER.Value > 0)
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_Users user = Helper_Users.GetUserByUserKey(anOrderDetails.ID_USER.Value);
                    fCurrentUser = user;
                    fUserContactNumber = user.CONTACT.Value;
                }
            }
        }

        private void SendCode(object sender, RoutedEventArgs e)
        {
            Random ran = new Random((int)DateTime.Now.Ticks);
            int num = ran.Next();
            num = num % 10000;
            fAuthCode = num.ToString().PadLeft(4, '0');

            if (!double.TryParse(ContactNumber, out fRequestAmount))
            {
                //do for error on conversion
                balance.Text = string.Format("Invalid Number: {0}", ContactNumber);
                Userlookup.Background = new SolidColorBrush(Colors.Red);
                return;
            }
            if (ContactNumber.IndexOf(".") < 0)
            {
                fRequestAmount = fRequestAmount / 100;
            }

            if (fRequestAmount > fCurrentUser.STORE_CREDIT_BALANCE.Value)
            {
                balance.Text = string.Format("Request amount bigger than balance: {0}", fRequestAmount);
                Userlookup.Background = new SolidColorBrush(Colors.Red);
                ResetKeys();
                return;
            }

            if (fRequestAmount > 0)
            {
                RqContent.Visibility = Visibility.Visible;
                rqstAmount.Text = string.Format("${0:N2}", fRequestAmount);

                STAfterContent.Visibility = Visibility.Visible;
                STAmountAfter.Text = string.Format("${0:N2}", fCurrentUser.STORE_CREDIT_BALANCE.Value - fRequestAmount);
            }
            else
            {
                balance.Text = string.Format("Request amount should not be less than 0: {0}", fRequestAmount);
                Userlookup.Background = new SolidColorBrush(Colors.Red);
            }

            ResetBackground();
            UpdateBalance(false);
            finish.Content = StoreCredit_VerifyCode;
            finish.Click -= SendCode;
            finish.Click += VerifyCode;
            ResetKeys();

            //sending code to user
            SendAuthCode(fAuthCode);
        }

        private void SendAuthCode(string authCode)
        {
            if (string.IsNullOrWhiteSpace(authCode))
                return;

            string message = string.Format("LooBapBap verification code is {0}", authCode);
            if (DalHarness.OPERATION_MODE == OperationMode.Production)
            {
                try
                {
                    SMS.SendSMS(message, fUserContactNumber);
                }
                catch (Exception e)
                {
                    ErrorLog.LogError(e);
                }
            }
        }
        private bool UpdateBalance(bool AttachHandler)
        {
            if (fCurrentUser != null && fCurrentUser.Key > 0)
            {
                //verified that current user is existing in database
                //show balance of store credit
                fStoreCredit = fCurrentUser.STORE_CREDIT_BALANCE.Value;
                if (fStoreCredit > 0)
                {
                    if (balance != null)
                    {
                        balance.Text = string.Format("${0:N2}", fStoreCredit);
                        if (finish?.Content.ToString() == StoreCredit_SendCode)
                        {
                            balance.Text += $"   Enter code";
                        }
                        else if (finish?.Content.ToString() == StoreCredit_Verify_Contact)
                        {
                            balance.Text += $"   Enter the amount";
                        }
                    }
                    ResetKeys();
                    if (AttachHandler)
                    {
                        finish.Content = StoreCredit_SendCode;
                        finish.Click -= VerifyUser;
                        finish.Click += SendCode;
                    }
                    return true;
                }
                else
                {
                    finish.IsEnabled = false;
                }
            }
            else
            {
                //wrong contact number
                Userlookup.Background = new SolidColorBrush(Colors.Red);
            }

            return false;
        }

        private void VerifyUser(object sender, RoutedEventArgs e)
        {
            DAL_EN_Users user = Helper_Users.GetUserByContactFromAPI(ContactNumber);
            if (user.Key > 0)
            {
                fCurrentUser = user;
                fUserContactNumber = user.CONTACT.Value;
                rOrderDetails.ID_USER.Value = user.Key;
                using (DalHarness harness = new DalHarness())
                {
                    harness.Update(rOrderDetails);
                }
            }

            UpdateBalance(true);
        }

        protected override void GenCustom()
        {
            if (balance != null)
            {
                balance.Text = string.Format("${0:N2}", fStoreCredit);
                return;
            }

            GridInfo stAfter = new GridInfo() { Component = new TextBox() { Text = "Store Credit After:", BorderThickness = new Thickness(0) } };
            STAmountAfter = new TextBox() { Text = string.Format("${0:N2}", fStoreCredit), BorderThickness = new Thickness(0) };
            GridInfo afterAmount = new GridInfo() { Component = STAmountAfter };
            STAfterContent = Gen_Grid.RenderGrid(new List<GridInfo>() { stAfter, afterAmount });
            STAfterContent.Visibility = Visibility.Collapsed;
            DockPanel.SetDock(STAfterContent, Dock.Bottom);
            Frame.Children.Add(STAfterContent);

            GridInfo request = new GridInfo() { Component = new TextBox() { Text = "Requested Amount:", BorderThickness = new Thickness(0) } };
            rqstAmount = new TextBox() { Text = string.Format("${0:N2}", fStoreCredit), BorderThickness = new Thickness(0) };
            GridInfo rAmount = new GridInfo() { Component = rqstAmount };
            RqContent = Gen_Grid.RenderGrid(new List<GridInfo>() { request, rAmount });
            RqContent.Visibility = Visibility.Collapsed;

            DockPanel.SetDock(RqContent, Dock.Bottom);
            Frame.Children.Add(RqContent);
            string message = string.Format("{0}", fStoreCredit == 0 ? "No Balance" : "$" + fStoreCredit.ToString("N2"));
            if (finish?.Content.ToString() == StoreCredit_Verify_Contact)
            {
                message = "Enter Contact Number";
            }
            else if (finish?.Content.ToString() == StoreCredit_SendCode)
            {
                message += $"   Enter the amount";
            }
            else if (finish?.Content.ToString() == StoreCredit_VerifyCode)
            {
                message += $"   Enter code";
            }

            balance = new TextBox() { Text = message, BorderThickness = new Thickness(0) };

            GridInfo stInfo = new GridInfo() { Component = new TextBox() { Text = "Store Credit:", BorderThickness = new Thickness(0) } };
            GridInfo balanceInfo = new GridInfo() { Component = balance, Width = 1.5 };
            Grid stContent = Gen_Grid.RenderGrid(new List<GridInfo>() { stInfo, balanceInfo });

            DockPanel.SetDock(stContent, Dock.Bottom);
            Frame.Children.Add(stContent);

        }

        private void SendCodeAgain(object sender, RoutedEventArgs e)
        {
            if (fAuthCode == ContactNumber)
            {
                rFinishHandle(fRequestAmount, e);
                return;
            }

            ResetKeys();
            SendAuthCode(fAuthCode);
        }

        private void VerifyCode(object sender, RoutedEventArgs e)
        {
            if (fAuthCode == ContactNumber)
            {
                rFinishHandle(fRequestAmount, e);
            }
            else
            {
                balance.Text = string.Format("Wrong Code: {0}", ContactNumber);
                ResetKeys();
                Userlookup.Background = new SolidColorBrush(Colors.Red);
                finish.Content = StoreCredit_SendCode;
                finish.Click -= SendCode;
                finish.Click -= VerifyCode;
                finish.Click -= SendCodeAgain;
                finish.Click += SendCodeAgain;
            }
        }

        protected override Button GenFinishButton()
        {
            finish = base.GenFinishButton();
            finish.Background = new SolidColorBrush(Colors.Aqua);
            finish.Content = StoreCredit_Verify_Contact;
            finish.Click -= rFinishHandle;
            finish.Click += VerifyUser;
            if (fCurrentUser != null && fCurrentUser.PKEY.Value != DalConst.KEY_UNDEFINED)
            {
                UpdateBalance(true);
            }

            return finish;
        }
    }
}
