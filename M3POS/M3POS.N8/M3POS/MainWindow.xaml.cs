using M3.API.M3P.Auth;
using M3.CreditCardTerminal;
using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Harness;
using M3.Delivery.Base;
using M3.Delivery.Fantuan;
using M3.Delivery.Skip;
using M3.Devlivery.HungryPanda;
using M3.Devlivery.WebOnline;
using M3.Email;
using M3.IpManager;
using M3.Ordering.StoreCredit;
using M3.Printing.Receipt;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using M3.SystemSettings;
using M3.TextService;
using M3.Uber;
using M3.WebApiClient;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services.Description;
using System.Windows;

namespace M3POS
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Dashboard fDashBoard;

        private WebApplication webApp;
        private Thread m_connectionToHost;
        private const int m_hostPort = 8733;

        public MainWindow()
        {
            var initStatic = Dashboard.SelectedColor;
            InitSystem();
            InitializeComponent();

            this.Closing += Window_OnClosing;
            Printer_Factory.RegisterPrinters();
            fDashBoard = new Dashboard(this);
            this.Top = 0;
            this.Left = 0;
            this.Content = fDashBoard.Render();
            this.Loaded += LoadFinish;
        }

        private void LoadFinish(object sender, RoutedEventArgs e)
        {
            if (sender is MainWindow)
            {
                MainWindow main = sender as MainWindow;
                main.WindowState = WindowState.Maximized;
            }
        }

        private void HostApplication()
        {
            m_connectionToHost = new Thread(() =>
            {
                InitOnlineService();
            });
            m_connectionToHost.Start();
        }

        private bool CanBindPort()
        {
            try
            {
                TcpListener listener = new TcpListener(IPAddress.Loopback, m_hostPort);
                listener.Start();
                listener.Stop();
                return true;
            }
            catch (SocketException)
            {
                return false;
            }
        }

        private void InitOnlineService()
        {
            try
            {
                while (!CanBindPort())
                {
                    Thread.Sleep(m_hostPort);
                }

                WebApplicationBuilder builder = WebApplication.CreateBuilder();
                builder.Services.AddControllers();
                webApp = builder.Build();
                webApp.UseRouting();
                webApp.UseCors(x => x.AllowAnyMethod().AllowAnyOrigin());
                var appBuilders = webApp.UseEndpoints(endpoints =>
                {
                    endpoints.MapControllers();
                });
                webApp.RunAsync($"http://*:{m_hostPort}");
            }
            catch
            {
                Delivery_WebOnline.OnlineOrderServiceActive = false;
            }
        }

        private void InitSystem()
        {
            KillSameApp();
            InitDatabase();
            InitSMS();
            InitCreditCardTerminal();
            InitPassCode();
            InitCashRegister();
            InitDelivery();
            InitTaxRate();
            InitPrint();
            InitEmail();
            HostApplication();
            InitWebApiServerService();
            InitIpManager();
            InitStoreCredit();
        }

        private void InitWebApiServerService()
        {
            string apiToken = $"WebAPI";
            if (DalHarness.OPERATION_MODE != OperationMode.Production)
            {
                apiToken += "_Debug";
            }
            string apiServerUri = ConfigurationManager.AppSettings[apiToken];
            WebApiClient_Manager.RegisterApiServer(apiServerUri);

            string storeId = ConfigurationManager.AppSettings["StoreId"];
            string encriptedStoreId = EncryptionHelper.Encrypt(storeId);
            string uriEncodedStoreId = HttpUtility.UrlEncode(encriptedStoreId);
            WebApiClient_Manager.RegisterStoreId(uriEncodedStoreId);
        }

        private void InitPassCode()
        {
            string pc = ConfigurationManager.AppSettings["PassCode"];
            string adminpc = ConfigurationManager.AppSettings["AdminPassCode"];
            Authorization_Keypad.RegisterPassCode(pc, adminpc);
            string customCode = ConfigurationManager.AppSettings["CustomCode"];
            Authorization_Keypad.RegisterCustomPW(customCode);
        }
        private void InitDatabase()
        {
            //database harness
            string mode = ConfigurationManager.AppSettings["OperatingMode"];
            int opMode = M3.Dal.Entity.DalConst.KEY_UNDEFINED;
            string sqlConnectionKey = "SQLDBConnection";
            if (int.TryParse(mode, out opMode))
            {
                if (opMode == (int)OperationMode.Debug)
                    sqlConnectionKey += "_DebugMode";
                else if (opMode == (int)OperationMode.Remote)
                    sqlConnectionKey += "_Remote";
            }
            if (opMode != M3.Dal.Entity.DalConst.KEY_UNDEFINED && Enum.IsDefined(typeof(OperationMode), opMode))
            {
                DalHarness.OPERATION_MODE = (OperationMode)opMode;
            }

            string fConnectionString = ConfigurationManager.ConnectionStrings[sqlConnectionKey].ConnectionString;
            DalHarness.RegisterConnectionString(fConnectionString);
            bool IsSchemaOk = DBSchemaChecker.CheckDatabaseSchema();
            if (!IsSchemaOk)
            {
                MessageboxManager msg = new MessageboxManager();
                msg.ShowMessagebox("Database Schema does not matched with actual database. please contact adminstrator", "Database Schema Error", MessageBoxImage.Error);
            }
        }

        private void InitCashRegister()
        {
            string cashIPAdress = ConfigurationManager.AppSettings["CashDrawerIPAddress"];
            string portStr = ConfigurationManager.AppSettings["CashDrawerPort"];
            CashDrawer_Management.RegisterParameters(cashIPAdress, Convert.ToInt32(portStr));
        }

        private void InitCreditCardTerminal()
        {
            //credit card terminal
            string accessToken = ConfigurationManager.AppSettings["SquareAccessToken"];
            string deviceName = ConfigurationManager.AppSettings["SquareDeviceName"];
            string locationId = ConfigurationManager.AppSettings["SquareLocationId"];
            string currency = ConfigurationManager.AppSettings["SquareCurrency"];
            string deviceId = ConfigurationManager.AppSettings["SquareDeviceID"];
            string tippingOptions = ConfigurationManager.AppSettings["SquareTippingOptions"];
            string mode = ConfigurationManager.AppSettings["SquareMode"];
            int env = -1;
            if (int.TryParse(mode, out env))
            {
                TerminalManagement.RegisterEnvironment(env);
                if (env == 1)
                {
                    accessToken = ConfigurationManager.AppSettings["SquareAccessToken_Debug"];
                    deviceName = ConfigurationManager.AppSettings["SquareDeviceName_Debug"];
                    locationId = ConfigurationManager.AppSettings["SquareLocationId_Debug"];
                    deviceId = ConfigurationManager.AppSettings["SquareDeviceID_Debug"];
                }
            }
            TerminalManagement.RegisterTerminalParams(accessToken, deviceName, locationId, currency, deviceId, tippingOptions);
        }

        private void InitSMS()
        {
            //SMS
            string sid = ConfigurationManager.AppSettings["AccountSid"];
            string authToken = ConfigurationManager.AppSettings["AuthToken"];
            string fromNumber = ConfigurationManager.AppSettings["FromNumber"];
            SMS.RegisterInfo(sid, authToken, fromNumber);
        }

        private void InitDelivery()
        {
            string uberRate = ConfigurationManager.AppSettings["Uber_Commission_Rate"];
            double d_uber;
            if (double.TryParse(uberRate, out d_uber))
            {
                Delivery_Uber uber = new Delivery_Uber();
                uber.RegisterComissionRate(d_uber);
                DeliveryManager.RegisterDelivery(uber);
                Processor_Transaction_Fees.RegisterCommissionRate(M3.Uber.Delivery_Uber.CONST_TYPE_VALUE, d_uber);
            }
            string skipRate = ConfigurationManager.AppSettings["Skip_Commision_Rate"];
            double d_skip;
            if (double.TryParse(skipRate, out d_skip))
            {
                Delivery_Skip skip = new Delivery_Skip();
                skip.RegisterComissionRate(d_skip);
                DeliveryManager.RegisterDelivery(skip);
                Processor_Transaction_Fees.RegisterCommissionRate(M3.Delivery.Skip.Delivery_Skip.CONST_TYPE_VALUE, d_skip);
            }
            string fantuanRate = ConfigurationManager.AppSettings["Fantuan_Commision_Rate"];
            double d_fantuan;
            if (double.TryParse(fantuanRate, out d_fantuan))
            {
                Delivery_Fantuan fantuan = new Delivery_Fantuan();
                fantuan.RegisterComissionRate(d_fantuan);
                DeliveryManager.RegisterDelivery(fantuan);
                Processor_Transaction_Fees.RegisterCommissionRate(M3.Delivery.Fantuan.Delivery_Fantuan.CONST_TYPE_VALUE, d_fantuan);
            }
            string hungryPandaRate = ConfigurationManager.AppSettings["HungryPanda_Commision_Rate"];
            double d_hungryPanda;
            if (double.TryParse(hungryPandaRate, out d_hungryPanda))
            {
                Delivery_HungryPanda hungryPanda = new Delivery_HungryPanda();
                hungryPanda.RegisterComissionRate(d_hungryPanda);
                DeliveryManager.RegisterDelivery(hungryPanda);
                Processor_Transaction_Fees.RegisterCommissionRate(M3.Devlivery.HungryPanda.Delivery_HungryPanda.CONST_TYPE_VALUE, d_hungryPanda);
            }
            string doorDashRate = ConfigurationManager.AppSettings["DoorDash_Commission_Rate"];
            double d_doorDash;
            if (double.TryParse(doorDashRate, out d_doorDash))
            {
                Delivery_DoorDash doorDash = new Delivery_DoorDash();
                doorDash.RegisterComissionRate(d_doorDash);
                DeliveryManager.RegisterDelivery(doorDash);
                Processor_Transaction_Fees.RegisterCommissionRate(M3.Devlivery.HungryPanda.Delivery_DoorDash.CONST_TYPE_VALUE, d_doorDash);
            }

            //web online
            Delivery_WebOnline online = new Delivery_WebOnline();
            online.RegisterComissionRate(0);
            DeliveryManager.RegisterDelivery(online);
        }

        private void InitTaxRate()
        {
            string taxRate = ConfigurationManager.AppSettings["TaxRate"];
            double rate = 0;
            if (!string.IsNullOrEmpty(taxRate) && double.TryParse(taxRate, out rate))
            {
                Processor_Transaction_Fees.TaxRate = rate;
            }
        }

        private void InitPrint()
        {
            string comName = ConfigurationManager.AppSettings["CompanyName"];
            POSSettings.CompanyName = comName;

            string comAddress = ConfigurationManager.AppSettings["CompanyAddress"];
            POSSettings.Address = comAddress;
            string comContact = ConfigurationManager.AppSettings["CompanyContact"];
            POSSettings.Contact = comContact;
            Print_Items.RegisterCompanyInfo(comName, comAddress, comContact);
        }

        private void InitEmail()
        {
            string from = ConfigurationManager.AppSettings["From"];
            string auth = ConfigurationManager.AppSettings["Auth"];
            string port = ConfigurationManager.AppSettings["Port"];
            string host = ConfigurationManager.AppSettings["Host"];
            EmailSettings.FromEmail = from;
            EmailSettings.AuthPW = auth;
            EmailSettings.Port = Convert.ToInt32(port);
            EmailSettings.Host = host;
        }

        private void InitIpManager()
        {
            IpManager.Init();
        }

        private void InitStoreCredit()
        {
            StoreCreditManager.RegisterStoreCreditMenuCategory();
            StoreCreditManager.RegisterStoreCredit();
        }

        private void KillSameApp()
        {
            var name = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            Process[] ps = Process.GetProcessesByName(name);
            var currentProcessId = System.Diagnostics.Process.GetCurrentProcess().Id;
            foreach (Process p in ps)
            {
                if (p.Id != currentProcessId)
                {
                    ErrorLog.LogMessage($"{p.ProcessName} has been terminated by new M3POS application.");
                    ErrorLog.LogMessage($"Existing PID:{p.Id}, New PID:{currentProcessId}.");
                    p.Kill();
                }
            }
        }

        private void Window_OnClosing(object sender, CancelEventArgs e)
        {
            if (fDashBoard.fTipsProcessor != null)
            {
                fDashBoard.fTipsProcessor.Dispose();
            }

            if (fDashBoard.fScheduledOrderProcesser != null)
            {
                fDashBoard.fScheduledOrderProcesser.Dispose();
            }

            if (webApp != null)
            {
                webApp.DisposeAsync();
                webApp = null;
            }

        }
    }
}
