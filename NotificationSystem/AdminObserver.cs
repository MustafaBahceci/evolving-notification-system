using System;

public class AdminObserver : INotificationObserver
{
    public void Update(string message)
    {
        Console.WriteLine("Admin bilgilendirildi: " + message);
    }
}