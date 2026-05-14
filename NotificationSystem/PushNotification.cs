using System;

public class PushNotification : INotification
{
    public void Send(string target, string message)
    {
        Console.WriteLine("Push bildirimi gönderiliyor...");
        Console.WriteLine("Cihaz Token: " + target);
        Console.WriteLine("Mesaj: " + message);
        Console.WriteLine("Push servisi kullanıldı.");
    }
}