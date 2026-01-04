using M3.Dal.App.ErrorLog;
using M3.Dal.Harness;
using M3.Email;
using M3.TextService;
using System;

namespace M3.API.Notification
{
    public class Notification
    {
        public enum NotificationType
        {
            SMS = 0,
            Email = 1,
            Both = 2,
            Either = 3,
        }

        public void SendNotification(NotificationInfo info)
        {
            if (info == null)
                return;
            try
            {

                if (info.NotificationType == NotificationType.Email || info.NotificationType == NotificationType.Both || info.NotificationType == NotificationType.Either)
                {
                    EmailInfo emailInfo = new EmailInfo();
                    emailInfo.Subject = "LooBapBap Notification Message";
                    emailInfo.Body = info.Message;
                    emailInfo.To = new System.Collections.Generic.List<string> { info.EmailAddress };
                    emailInfo.Bcc = new System.Collections.Generic.List<string> { M3.SystemSettings.POSSettings.AdminEmail };

                    SendEmail sendEmail = new SendEmail(emailInfo);
                    bool result = sendEmail.Send();
                    if (result && info.NotificationType == NotificationType.Either)
                    {
                        return;
                    }
                }

                if (info.NotificationType == NotificationType.SMS || info.NotificationType == NotificationType.Both)
                {
                    if (DalHarness.OPERATION_MODE == OperationMode.Production && SMS.Vaildate(info.Contact))
                    {
                        SMS.SendSMS(info.Message, info.Contact);
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
            }

        }
    }
}
