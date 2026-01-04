using System;

namespace M3.Email.Verification
{
    public class VerificationEmailInfo : EmailInfo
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
            return string.Format("Email address confirmation from {0}", SystemSettings.POSSettings.CompanyName);
        }

        private string GenerateBody()
        {
            string body = string.Format(@"Hello {0}
<br>
<br>
Congratutation! Your account has been created succesfully.
<br>
<br>
Please click the following <a href='{1}'>Link</a> to confirm your email address.
</br>
The <a href='{1}'>Link</a> will be valid until {2} (EST).
<br>
<br>

If you cannot click the link, Please copy the url of link and past it in any web browser.", To != null && To.Count > 0 ? To[0] : string.Empty, ConfirmationLink, ValidTime);

            return body;
        }
    }
}
