using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Data.SqlClient;
using System.IO;
using System.Threading;

namespace M3.Dal.App.ErrorLog
{
    public static class ErrorLog
    {
        public const string LOG_FILE_NAME = @".\M3LogFile.txt";
        private static object fLogLock;
        static ErrorLog()
        {
            fLogLock = new object();
        }

        private static void CreateLogFile()
        {
            try
            {
                lock (fLogLock)
                {
                    if (!System.IO.File.Exists(LOG_FILE_NAME))
                    {
                        using (FileStream fs = new FileStream(LOG_FILE_NAME, FileMode.Create, FileAccess.Write))
                        {
                            fs.Flush();
                        }
                    }
                }
            }
            catch (Exception e) { e.ToString(); }
            finally { }
        }

        public static void LogErrorInFile(Exception exception, string aMessage = "")
        {
            CreateLogFile();
            try
            {
                lock (fLogLock)
                {
                    using (StreamWriter sw = File.AppendText(LOG_FILE_NAME))
                    {
                        if (!string.IsNullOrEmpty(aMessage))
                        {
                            sw.WriteLine(string.Format("{0}:{1}", DateTime.Now, aMessage));
                        }

                        if (exception != null)
                        {
                            sw.WriteLine(string.Format("{0}:{1}", DateTime.Now, exception.Message));
                            sw.WriteLine(string.Format("{0}:{1}", DateTime.Now, exception.StackTrace));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                e.ToString();
            }
        }

        public static void LogMessage(string aMessage)
        {
            CreateLogFile();

            try
            {
                lock (fLogLock)
                {
                    using (StreamWriter sw = File.AppendText(LOG_FILE_NAME))
                    {
                        if (!string.IsNullOrEmpty(aMessage))
                        {
                            sw.WriteLine(string.Format("{0}:{1}", DateTime.Now, aMessage));
                        }
                    }
                }
            }
            catch (Exception e)
            {
                e.ToString();
            }
        }

        public static void LogError(Exception e, bool noDBLog = false)
        {
            LogErrorInFile(e);
            if (e is SqlException || e is ThreadAbortException || noDBLog)
                return;

            using (DalHarness harness = new DalHarness())
            {
                try
                {
                    DAL_EN_ErrorLog log = new DAL_EN_ErrorLog();
                    log.DATE.Value = DateTime.Now;
                    log.LOG.Value = e.StackTrace;
                    //need to encode to avoid error from message
                    log.Message.Value = string.Format("\"{0}\"", e.Message);

                    harness.Insert(log);
                }
                catch (Exception innerE)
                {
                    LogErrorInFile(innerE);
                }
            }
        }

        public static void LogDebug(string aMessage)
        {
            LogErrorInFile(null, aMessage);
            using (DalHarness harness = new DalHarness())
            {
                try
                {
                    DAL_EN_ErrorLog log = new DAL_EN_ErrorLog();
                    log.DATE.Value = DateTime.Now;
                    log.Message.Value = aMessage;

                    harness.Insert(log);
                }
                catch (Exception innerE)
                {
                    LogErrorInFile(innerE);
                }
            }
        }
    }
}
