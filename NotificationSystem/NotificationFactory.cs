using System;

public class NotificationFactory
{
    public static INotification CreateNotification(string type)
    {
        if (type == "email")
        {
            return new EmailNotification();
        }
        else if (type == "sms")
        {
            return new SmsNotification();
        }
        else if (type == "push")
        {
            return new PushNotification();
        }
        else
        {
            throw new ArgumentException("Bilinmeyen bildirim tipi: " + type);
        }
    }
}