using System;

public class LoggingNotificationDecorator : NotificationDecorator
{
    public LoggingNotificationDecorator(INotification notification)
        : base(notification)
    {
    }

    public override void Send(string target, string message)
    {
        Console.WriteLine("LOG: Bildirim gönderme işlemi başladı.");

        base.Send(target, message);

        Console.WriteLine("LOG: Bildirim başarıyla gönderildi.");
    }
}