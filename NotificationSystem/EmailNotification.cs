using System;

public class EmailNotification : INotification
{
    public void Send(string target, string message)
    {
        Console.WriteLine("E-posta gönderiliyor...");
        Console.WriteLine("Alıcı: " + target);
        Console.WriteLine("Mesaj: " + message);
        Console.WriteLine("SMTP ayarları kullanıldı.");
    }
}