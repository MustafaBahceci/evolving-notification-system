using System;

public class FastSendingStrategy : ISendingStrategy
{
    public void Send(string target, string message)
    {
        Console.WriteLine("Hızlı gönderim yapıldı.");
        Console.WriteLine("Hedef: " + target);
        Console.WriteLine("Mesaj: " + message);
    }
}