using M3.Dal.Harness;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Xml.Linq;

namespace M3.Rendering.Ordering
{
    public enum KeyPadMode
    {
        Default = 0,
        Admin = 1,
        Custom = 2,
        Store = 3,
    }

    public class Authorization_Keypad : Popup
    {
        private Window fMain;
        private TextBox fKeyPressed = new TextBox();
        private static string fPassCode;
        private static string fAdminPassCode;
        private RoutedEventHandler fFinishHandler;
        //private bool fIsAdmin;
        private KeyPadMode fMode;
        private static string fCustomPW;
        private static KeyPadMode fAuthorizedLevel = KeyPadMode.Default;

        public static bool KeyBypass { get; set; }

        public Authorization_Keypad(Window aMain, RoutedEventHandler aFinishHandler, KeyPadMode aMode)
        {
            fMain = aMain;
            fFinishHandler += aFinishHandler;
            fMode = aMode;
            Init();
        }

        public static void RegisterPassCode(string aPassCode, string AdminPassCode)
        {
            fPassCode = aPassCode;
            fAdminPassCode = AdminPassCode;
        }

        public static void RegisterCustomPW(string aPassCode)
        {
            fCustomPW = aPassCode;
        }

        private void Init()
        {
            this.Height = 600;
            this.Width = 300;
            this.VerticalOffset = fMain.Height / 2 - 300;
            this.HorizontalOffset = fMain.Width / 2 - 100;
            this.Placement = PlacementMode.RelativePoint;


            //showing pop up so that user sets startup cash
            DockPanel trackPnl = new DockPanel();
            fKeyPressed.Text = string.Empty;
            fKeyPressed.FontSize = 20;
            fKeyPressed.TextAlignment = TextAlignment.Center;
            fKeyPressed.IsEnabled = false;
            DockPanel.SetDock(fKeyPressed, Dock.Top);
            trackPnl.Children.Add(fKeyPressed);

            GenCalcKeyPad fGenkeypad = new GenCalcKeyPad();
            fGenkeypad.UpdateAmount += UpdateAmount;
            Grid keypad = fGenkeypad.RenderKeyPad();

            DockPanel.SetDock(keypad, Dock.Bottom);
            trackPnl.Children.Add(keypad);

            Button cancel = new Button() { Content = "Cancel", Height = 60, Style = Application.Current.Resources["MenuCatRoundButton"] as Style, Background = new SolidColorBrush(Colors.LightPink) };
            cancel.Click += Cancel_Click;

            DockPanel.SetDock(cancel, Dock.Bottom);
            trackPnl.Children.Add(cancel);

            Button Finish = new Button() { Content = "Finish", Height = 60, Style = Application.Current.Resources["MenuCatRoundButton"] as Style, Background = new SolidColorBrush(Colors.LightBlue) };
            Finish.Click += CashTrackFinish_Click;

            DockPanel.SetDock(Finish, Dock.Bottom);
            trackPnl.Children.Add(Finish);


            Border border = new Border();
            border.Background = new SolidColorBrush(Colors.White);
            border.BorderThickness = new Thickness(1);
            border.BorderBrush = new SolidColorBrush(Colors.SlateGray);
            border.CornerRadius = new CornerRadius(5);
            border.Child = trackPnl;
            this.Child = border;
        }

        public void Render()
        {
            fMain.IsEnabled = false;
            this.IsOpen = true;
        }


        private static bool IsAuthorizedWithCustomPW(string aPassCode, KeyPadMode aMode)
        {
            if (KeyBypass)
                return true;

            if (aMode == KeyPadMode.Custom)
            {
                return fCustomPW == aPassCode;
            }

            return aPassCode == fPassCode;
        }

        public static bool IsAuthorized(string aPassCode, KeyPadMode aMode)
        {
            switch (aMode)
            {
                case KeyPadMode.Admin:
                    fAuthorizedLevel = KeyPadMode.Admin;
                    return aPassCode.StartsWith(fAdminPassCode);
                case KeyPadMode.Store:
                    if (aPassCode.StartsWith(fAdminPassCode))
                    {
                        fAuthorizedLevel = KeyPadMode.Admin;
                        return true;
                    }
                    else if (fPassCode.StartsWith(aPassCode))
                    {
                        fAuthorizedLevel = KeyPadMode.Store;
                        return true;
                    }

                    return false;
                default:
                    return aMode == KeyPadMode.Admin ? aPassCode.StartsWith(fAdminPassCode) : IsAuthorizedWithCustomPW(aPassCode, aMode);
            }
        }

        private void UpdateAmount(double anAmount)
        {
            fKeyPressed.Text = string.Format("{0}", anAmount * 100);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            fMain.IsEnabled = true;
            this.IsOpen = false;
        }


        private void CashTrackFinish_Click(object sender, RoutedEventArgs e)
        {
            if (IsAuthorized(fKeyPressed.Text, fMode))
            {
                fMain.IsEnabled = true;
                string code = fKeyPressed.Text.Replace(fAdminPassCode, "");
                string result = $"{fAuthorizedLevel},{code}";
                fFinishHandler?.Invoke(result, e);
                this.IsOpen = false;
            }
            else
            {
                fKeyPressed.Background = new SolidColorBrush(Colors.Red);
            }
        }
    }
}
