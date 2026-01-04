using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace M3.Email
{
    public class PayrollEmailInfo : EmailInfo
    {
        public DAL_EN_Employees Employee { get; set; }
        public double Hours { get; set; }
        public DateTime PayStart { get; set; }
        public DateTime PayEnd { get; set; }

        public string AttachedFilePath { get; set; }

        private List<string> m_to;
        public override List<string> To
        {
            get
            {
                if (Employee != null && !string.IsNullOrWhiteSpace(Employee.EmailAddress.Value))
                {
                    m_to = new List<string>();
                    m_to.Add(Employee.EmailAddress.Value);
                }

                return m_to;
            }
            set { m_to = value; }
        }

        public override string Subject
        {
            get
            {
                return GenerateSubject();
            }
            set => base.Subject = value;
        }

        private List<Attachment> m_attachments;
        public override List<Attachment> Attachements
        {
            get
            {
                if (m_attachments == null || m_attachments.Count == 0)
                {
                    m_attachments = new List<Attachment>();
                    if (!string.IsNullOrWhiteSpace(AttachedFilePath) && File.Exists(AttachedFilePath))
                    {
                        Attachment attachment = new Attachment(AttachedFilePath);
                        m_attachments.Add(attachment);
                    }
                }

                return m_attachments;
            }
            set => m_attachments = value;
        }

        public override string Body
        {
            get
            {
                return GenerateBody();
            }
            set => base.Body = value;
        }

        private string GenerateSubject()
        {
            return string.Format("{0} Paystub for {1}", SystemSettings.POSSettings.CompanyName, Employee.NAME.Value);
        }

        private string GenerateBody()
        {
            string body = string.Format(@"Period: {0} ~ {1}
Work hours: {2} hours

Paystub has been attached to this email", PayStart.ToShortDateString(), PayEnd.ToShortDateString(), Hours);

            return body;
        }
    }
}
