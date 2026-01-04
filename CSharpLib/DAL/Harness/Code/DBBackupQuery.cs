using System;
using System.Data.SqlClient;

namespace M3.Dal.Harness
{
    internal class DBBackupQuery
    {
        private static string s_databaseName { get; set; }
        public static string DatabaseName
        {
            get
            {
                if (string.IsNullOrEmpty(s_databaseName))
                {
                    SqlConnection connection = new SqlConnection(DalHarness.ConnectionString);
                    s_databaseName = connection.Database;
                }

                return s_databaseName;
            }
        }

        public static string Path => "c:\\DBBackup";

        public static string BackupQuery()
        {
            if (!System.IO.File.Exists(Path))
            {
                System.IO.Directory.CreateDirectory(Path);
            }

            return $"USE {DatabaseName};\r\nBACKUP DATABASE {DatabaseName}\r\nTO DISK = '{Path}\\{DatabaseName}_{DateTime.Now.ToString("MM-dd-yyyy-H-mm-ss")}.bak'\r\n   WITH FORMAT,\r\n      MEDIANAME = '{DatabaseName} Backups',\r\n      NAME = 'Full Backup of {DatabaseName}';";
        }
    }
}
