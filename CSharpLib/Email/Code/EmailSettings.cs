using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Email
{
    public static class EmailSettings
    {
        public static string FromEmail { get; set; }
        public static string Host { get; set; }
        public static string AuthPW { get; set; }
        public static int Port { get; set; }
        public static bool EnableSsl { get; set; } = true;
    }
}
