using CefSharp;
using System;
using System.Collections.Generic;
using System.IO;

namespace M3.Payroll
{
  public class PayrollDownloadHandler : IDownloadHandler
  {
    public event EventHandler<DownloadItem> OnBeforeDownloadFired;

    public event EventHandler<DownloadItem> OnDownloadUpdatedFired;

    public event EventHandler OnDownloadFinished;

    public const string PayrollFolderName = "Payroll";
    private string m_payrollPath;

    public HashSet<string> FilesDownloaded = new HashSet<string>();

    public PayrollDownloadHandler()
    {
      m_payrollPath = Path.Combine(Directory.GetCurrentDirectory(), PayrollFolderName);
      if (!Directory.Exists(m_payrollPath))
      {
        Directory.CreateDirectory(m_payrollPath);
      }
    }

    public bool CanDownload(IWebBrowser chromiumWebBrowser, IBrowser browser, string url, string requestMethod)
    {
      return true;
    }

    public void OnBeforeDownload(IWebBrowser chromiumWebBrowser, IBrowser browser, DownloadItem downloadItem, IBeforeDownloadCallback callback)
    {
      OnBeforeDownloadFired?.Invoke(this, downloadItem);

      if (!callback.IsDisposed)
      {
        using (callback)
        {
          string filePath = Path.Combine(m_payrollPath, downloadItem.SuggestedFileName);
          FilesDownloaded.Add(filePath);
          callback.Continue(filePath, showDialog: false);
        }
      }
    }

    public void OnDownloadUpdated(IWebBrowser chromiumWebBrowser, IBrowser browser, DownloadItem downloadItem, IDownloadItemCallback callback)
    {
      OnDownloadUpdatedFired?.Invoke(this, downloadItem);
      if (downloadItem.IsValid)
      {
        // Show progress of the download
        if (downloadItem.IsInProgress && (downloadItem.PercentComplete != 0))
        {
          Console.WriteLine(
              "Current Download Speed: {0} bytes ({1}%)",
              downloadItem.CurrentSpeed,
              downloadItem.PercentComplete
          );
        }

        if (downloadItem.IsComplete)
        {
          Console.WriteLine("The download has been finished !");
          OnDownloadFinished?.Invoke(this, EventArgs.Empty);
        }
      }
    }

        bool IDownloadHandler.OnBeforeDownload(IWebBrowser chromiumWebBrowser, IBrowser browser, DownloadItem downloadItem, IBeforeDownloadCallback callback)
        {
            OnBeforeDownloadFired?.Invoke(this, downloadItem);

            if (!callback.IsDisposed)
            {
                using (callback)
                {
                    string filePath = Path.Combine(m_payrollPath, downloadItem.SuggestedFileName);
                    FilesDownloaded.Add(filePath);
                    callback.Continue(filePath, showDialog: false);
                }
            }

            return true;
        }
    }
}
