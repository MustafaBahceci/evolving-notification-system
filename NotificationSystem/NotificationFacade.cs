public class NotificationFacade
{
    public void SendNotification(
        string type,
        string target,
        string message)
    {
        INotification notification =
            NotificationFactory.CreateNotification(type);

        notification =
            new LoggingNotificationDecorator(notification);

        notification.Send(target, message);
    }
}