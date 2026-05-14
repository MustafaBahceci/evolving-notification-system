using System;

public class LogObserver : INotificationObserver
{
    public void Update(string message)
    {
        Console.WriteLine("Log kaydı oluşturuldu: " + message);
    }
}