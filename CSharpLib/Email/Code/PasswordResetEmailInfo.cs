using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Email.Verification
{
    public class PasswordResetEmailInfo : EmailInfo
    {
        public string ConfirmationLink { get; set; }
        public override string Subject
        {
            get
            {
                return GenerateSubject();
            }
            set => base.Subject = value;
        }

        public DateTime ValidTime { get; set; } = DateTime.Now.AddHours(2);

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
            return string.Format("Reset password from {0}", SystemSettings.POSSettings.CompanyName);
        }

        private string GenerateBody()
        {
            string body = string.Format(@"Hello {0}
<br>
<br>
the new password has been applied to your id.<br>
<br>
Please click the following <a href='{1}'>Link</a> to confirm that you have changed your password.
</br>
The <a href='{1}'>Link</a> will be valid until {2} (EST).
<br>
<br>

If you cannot click the link, Please copy the url of link and past it in any web browser.", To != null && To.Count > 0 ? To[0] : string.Empty, ConfirmationLink, ValidTime);

            return body;
        }
    }
}
