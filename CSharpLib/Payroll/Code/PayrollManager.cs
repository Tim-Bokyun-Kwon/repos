using CefSharp;
using CefSharp.OffScreen;
using M3.Dal.App.ErrorLog;
using System;
using System.Collections.Generic;
using System.Threading;

namespace M3.Payroll
{
    public class PayrollManager : IDisposable
    {
        private const string PayrollCalculatorUrl = "https://www.canada.ca/en/revenue-agency/services/e-services/digital-services-businesses/payroll-deductions-online-calculator.html";

        private PayrollInfo m_info;
        private ChromiumWebBrowser m_broser;
        private HashSet<string> m_urlHistory;
        private ScriptGenerator m_scriptGenerator;

        public event EventHandler OnDownloadFinished;

        public const double MinWageToGeneratePayrol = 25;

        public PayrollManager(PayrollInfo info)
        {
            m_info = info;
            m_urlHistory = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase);
            m_scriptGenerator = new ScriptGenerator(info);
        }

        public bool GeneratePayroll()
        {
            if (m_info.PayAmount < MinWageToGeneratePayrol)
                return false;

            m_broser = new ChromiumWebBrowser(PayrollCalculatorUrl);
            m_broser.LoadingStateChanged += BrowserLoadingStateChanged;
            m_broser.ConsoleMessage += ConsoleMesssage;
            PayrollDownloadHandler handler = new PayrollDownloadHandler();
            handler.OnDownloadFinished += OnDownloadFinish;
            m_broser.DownloadHandler = handler;

            return true;
        }

        public PayrollInfo GetPayrollInfo()
        {
            return m_info;
        }

        public PayrollDownloadHandler GetDownloadHandler()
        {
            return m_broser.DownloadHandler as PayrollDownloadHandler;
        }

        private void OnDownloadFinish(object sender, EventArgs e)
        {
            OnDownloadFinished?.Invoke(this, e);
        }

        private async void BrowserLoadingStateChanged(object sender, LoadingStateChangedEventArgs e)
        {
            if (!e.IsLoading)
            {
                if (!m_urlHistory.Contains(m_broser.Address))
                {
                    ErrorLog.LogMessage($"page {m_broser.Address} loaded!");
                    m_urlHistory.Add(m_broser.Address);
                    var currentScript = m_scriptGenerator.GenScript(m_broser.Address);
                    var scriptTemplate = "(function () { " + currentScript + " })();";
                    ErrorLog.LogMessage($"Scrip: {scriptTemplate}");
                    Thread.Sleep(200);
                    m_broser.EvaluateScriptAsync(scriptTemplate);
                }
            }
            else
            {
                Console.WriteLine($"page {m_broser.Address} is loading!");
                Thread.Sleep(300);
            }
        }

        private void ConsoleMesssage(object sender, ConsoleMessageEventArgs e)
        {
            if (e.Level == LogSeverity.Info)
            {

            }
            else
            {
                var A = e.Message;
            }
            if (e.Level == LogSeverity.Error)
            {
                var A = e.Message;
            }
        }

        public void Dispose()
        {
            m_broser?.Dispose();
            m_broser = null;
        }
    }
}
