using System;

public class SmsNotification : INotification
{
    public void Send(string target, string message)
    {
        Console.WriteLine("SMS gönderiliyor...");
        Console.WriteLine("Telefon: " + target);
        Console.WriteLine("Mesaj: " + message);
        Console.WriteLine("SMS sağlayıcısı kullanıldı.");
    }
}