using System;

class Program
{
    static void Main()
    {
        NotificationFacade facade = new NotificationFacade();

        facade.SendNotification("email", "mustafa@example.com", "Facade çalışıyor!");
        facade.SendNotification("sms", "+905551112233", "SMS bildirimi gönderildi.");
        facade.SendNotification("push", "device-token-123", "Push bildirimi gönderildi.");
        NotificationContext fastContext =
    new NotificationContext(new FastSendingStrategy());

        fastContext.ExecuteStrategy(
            "mustafa@example.com",
            "Strategy ile hızlı gönderim"
        );

        NotificationContext secureContext =
            new NotificationContext(new SecureSendingStrategy());

        secureContext.ExecuteStrategy(
            "+905551112233",
            "Strategy ile güvenli gönderim"

        );
        NotificationSubject subject = new NotificationSubject();

        subject.AddObserver(new AdminObserver());
        subject.AddObserver(new LogObserver());

        subject.NotifyObservers("Yeni bildirim gönderildi.");
    }
}