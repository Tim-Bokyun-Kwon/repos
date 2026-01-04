using M3.Dal.App.ErrorLog;
using System;
using System.Net;
using System.Net.Mail;

namespace M3.Email
{
    public class SendEmail
    {
        private EmailInfo m_info;

        public SendEmail(EmailInfo emailInfo)
        {
            m_info = emailInfo;
        }


        private bool IsValid()
        {
            bool result = m_info.To != null && m_info.To.Count > 0 && m_info.To.Find(emailAddress => !string.IsNullOrWhiteSpace(emailAddress)) != null;

            return result;
        }

        public bool Send()
        {
            if (!IsValid())
            {
                return false;
            }

            try
            {
                using (MailMessage message = new MailMessage())
                using (SmtpClient smtp = new SmtpClient())
                {
                    message.From = new MailAddress(EmailSettings.FromEmail);
                    foreach (string toEmailAddress in m_info.To)
                    {
                        message.To.Add(toEmailAddress);
                    }
                    message.Subject = m_info.Subject;
                    message.IsBodyHtml = m_info.IsBodyHtml; //to make message body as html  
                    message.Body = m_info.Body;

                    foreach (Attachment attachment in m_info.Attachements)
                    {
                        message.Attachments.Add(attachment);
                    }
                    smtp.Port = EmailSettings.Port;
                    smtp.Host = EmailSettings.Host; //for gmail host  
                    smtp.EnableSsl = EmailSettings.EnableSsl;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new NetworkCredential(EmailSettings.FromEmail, EmailSettings.AuthPW);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                    smtp.Send(message);

                    return true;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
                return false;
            }
        }

    }
}
