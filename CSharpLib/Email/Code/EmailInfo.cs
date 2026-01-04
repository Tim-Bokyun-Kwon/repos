using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace M3.Email
{
    public class EmailInfo
    {
        public virtual List<string> To { get; set; } = new List<string>();
        public virtual List<string> Cc { get; set; } = new List<string>();
        public virtual List<string> Bcc { get; set; } = new List<string>();
        public bool IsBodyHtml { get; set; }
        public virtual string Subject { get; set; }
        public virtual string Body { get; set; }
        public virtual List<Attachment> Attachements { get; set; } = new List<Attachment>();
    }
}
