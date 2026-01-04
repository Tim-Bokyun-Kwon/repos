using CefSharp;
using CefSharp.OffScreen;
using System;
using System.IO;

namespace M3.Payroll
{
  public class CefAppConfig
  {
    public static void Initialize()
    {
      CefSharpSettings.SubprocessExitIfParentProcessClosed = true;

      var settings = new CefSettings()
      {
        CachePath = Path.Combine(Environment.GetFolderPath(
                                   Environment.SpecialFolder.LocalApplicationData), @"CefSharp\Cache")
      };
      Cef.Initialize(settings, performDependencyCheck: true, browserProcessHandler: null);
    }

    public static void Shutdown()
    {
      Cef.Shutdown();
    }
  }
}
