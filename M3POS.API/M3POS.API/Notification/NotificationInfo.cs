using static M3.API.Notification.Notification;

namespace M3.API.Notification
{
    public class NotificationInfo
    {
        public NotificationType NotificationType { get; set; }

        public string Message { get; set; }

        public string Contact { get; set; }

        public string EmailAddress { get; set; }
    }
}
