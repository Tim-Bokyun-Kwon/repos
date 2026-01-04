using M3.Dal.App.ErrorLog;
using M3.Payroll;
using System;
using System.Windows;
using static NPOI.HSSF.Util.HSSFColor;

namespace M3POS
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            CefAppConfig.Initialize();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                ErrorLog.LogMessage($"{DateTime.Now}: Application, {nameof(OnExit)} M3POS has been terminated.");
                ErrorLog.LogMessage($"{DateTime.Now}: Application, {nameof(OnExit)} Application Exit Code:{e.ApplicationExitCode.ToString()}.");
                CefAppConfig.Shutdown();
                base.OnExit(e);
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }
    }
}
