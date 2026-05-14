using System;

public class SecureSendingStrategy : ISendingStrategy
{
    public void Send(string target, string message)
    {
        Console.WriteLine("Güvenli gönderim yapıldı.");
        Console.WriteLine("Şifreleme aktif.");
        Console.WriteLine("Hedef: " + target);
        Console.WriteLine("Mesaj: " + message);
    }
}