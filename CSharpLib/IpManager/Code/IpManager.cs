using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.WebApiClient;
using System;
using System.Configuration;
using System.Net;
using System.Timers;
using Twilio.TwiML.Messaging;

namespace M3.IpManager
{
    public class IpManager
    {
        private const string IPINFO_URL = @"http://ipinfo.io/ip";
        private const int ConnectionInterval_MS = 60 * 1000;//1 min
        private const int PublicIpaddressCheckInterval_MS = 3 * 60 * 60 * 1000; //3 hour

        public static bool InternetConnected { get; set; }


        [System.Runtime.InteropServices.DllImport("wininet.dll")]
        private extern static bool InternetGetConnectedState(out int description, int reservedValue);

        private static Timer internetCheckTimer;
        private static Timer publicIpaddressCheckTimer;
        private static string adminContact;
        private static bool IsStartCheckingIpaddress;


        public static void CheckNet(object sender, ElapsedEventArgs e)
        {
            if (sender is Timer)
            {
                Timer timer = sender as Timer;
                timer.Interval = ConnectionInterval_MS;
                timer.Stop();
                timer.Start();
            }

            int desc;
            InternetConnected = InternetGetConnectedState(out desc, 0);
        }

        static IpManager()
        {
            adminContact = ConfigurationManager.AppSettings["AdminContact"];
            IsStartCheckingIpaddress = false;

            internetCheckTimer = new Timer();
            internetCheckTimer.Elapsed += CheckNet;
            internetCheckTimer.Start();

            publicIpaddressCheckTimer = new Timer();
            publicIpaddressCheckTimer.Elapsed += UpdateIpAddressChanged;
            publicIpaddressCheckTimer.Start();
        }

        public static void Init() { }

        private static string GetCurrentPublicIpAddress()
        {
            string publicIpaddress = string.Empty;
            try
            {
                WebClient rqst = new WebClient();
                publicIpaddress = rqst.DownloadString(IPINFO_URL);
            }
            catch (Exception ex)
            {
                ErrorLog.LogMessage($"{nameof(GetCurrentPublicIpAddress)} has occurred unexpected error. \nError Message: {ex.Message} \nDetails: {ex.StackTrace}");
            }

            return publicIpaddress;
        }

        public bool IsInternetConnected()
        {
            string ipaddress = GetCurrentPublicIpAddress();

            return !string.IsNullOrWhiteSpace(ipaddress);
        }

        private static async void UpdateIpAddressChanged(object sender, ElapsedEventArgs e)
        {
            if (sender is Timer)
            {
                Timer timer = sender as Timer;
                timer.Stop();
                timer.Interval = PublicIpaddressCheckInterval_MS;
                timer.Start();
            }

            string ipaddress = GetCurrentPublicIpAddress();
            if (string.IsNullOrWhiteSpace(ipaddress))
                return;

            if (!IsStartCheckingIpaddress)
            {
                IsStartCheckingIpaddress = true;
                try
                {
                    using (DalHarness harness = new DalHarness())
                    {
                        DAL_EN_IpManager ipManager = new DAL_EN_IpManager();
                        harness.Read(ipManager);

                        bool changed = ipManager.Key == DalConst.KEY_UNDEFINED || ipaddress != ipManager.Address.Value;

                        if (changed)
                        {
                            UpdateIpaddress(ipaddress);
                        }

                        WebApiClient_Manager clientManager = new WebApiClient_Manager();
                        string ip = await clientManager.GetStoreIpaddress();

                        if (string.IsNullOrWhiteSpace(ip) && DalHarness.OPERATION_MODE == OperationMode.Production)
                        {
                            string message = $"Web API server is down.";
                            TextService.SMS.SendSMS(message, adminContact);
                        }
                        else if (ip != ipaddress)
                        {
                            if (DalHarness.OPERATION_MODE == OperationMode.Production)
                            {
                                if (!string.IsNullOrWhiteSpace(adminContact))
                                {
                                    try
                                    {
                                        string comName = ConfigurationManager.AppSettings["CompanyName"];
                                        string message = $"{comName}'s public ipaddress has been changed. New Ipaddress: {ipaddress}";
                                        TextService.SMS.SendSMS(message, adminContact);
                                    }
                                    catch (Exception ex)
                                    {
                                        ErrorLog.LogError(ex);
                                    }
                                }

                                WebApiClient_Manager client = new WebApiClient_Manager();
                                var ipWithPort = $"{ipaddress}:8733";
                                await client.UpdateStoreIpaddress(ipWithPort);
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    ex.ToString();
                }
                finally
                {
                    IsStartCheckingIpaddress = false;
                }
            }
        }


        private static void UpdateIpaddress(string ipAddress)
        {
            if (DalHarness.OPERATION_MODE != OperationMode.Production)
                return;

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ipAddress = GetCurrentPublicIpAddress();
            }

            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_IpManager ipManager = new DAL_EN_IpManager();
                harness.Read(ipManager);

                ipManager.Address.Value = ipAddress;
                ipManager.DATE_Created.Value = DateTime.Now;
                if (ipManager.Key == DalConst.KEY_UNDEFINED)
                {
                    harness.Insert(ipManager);
                }
                else
                {
                    harness.Update(ipManager);
                }
            }
        }
    }
}
