using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Rest.Lookups.V2;
using Twilio.Types;

namespace M3.TextService
{
    public class SMS
    {
        private static string AccountSid = string.Empty;
        private static string AuthToken = string.Empty;
        private static string FromNumber = string.Empty;

        public static void RegisterInfo(string anAccountSid, string anAuthToken, string aFromNumber)
        {
            AccountSid = anAccountSid;
            AuthToken = anAuthToken;
            FromNumber = aFromNumber;
        }

        public static bool Vaildate(string aPhoneNumber)
        {
            try
            {
                TwilioClient.Init(AccountSid, AuthToken);
                var phoneNumber = PhoneNumberResource.Fetch(pathPhoneNumber: aPhoneNumber);

                return phoneNumber.Valid.HasValue && phoneNumber.Valid.Value;
            }
            catch(Exception e)
            {
                return false;
            }


        }

        public static MessageResource SendSMS(string aMessage, string aPhoneNumber)
        {
            TwilioClient.Init(AccountSid, AuthToken);

            MessageResource message = MessageResource.Create(
                   body: aMessage,
                   from: new Twilio.Types.PhoneNumber(FromNumber),
                   to: new Twilio.Types.PhoneNumber(aPhoneNumber)
               );


            return message;
        }
    }
}
