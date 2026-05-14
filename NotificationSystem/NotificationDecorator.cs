public abstract class NotificationDecorator : INotification
{
    protected INotification notification;

    public NotificationDecorator(INotification notification)
    {
        this.notification = notification;
    }

    public virtual void Send(string target, string message)
    {
        notification.Send(target, message);
    }
}