using System;
using System.Collections.Generic;

public class NotificationSubject
{
    private List<INotificationObserver> observers =
        new List<INotificationObserver>();

    public void AddObserver(INotificationObserver observer)
    {
        observers.Add(observer);
    }

    public void NotifyObservers(string message)
    {
        foreach (INotificationObserver observer in observers)
        {
            observer.Update(message);
        }
    }
}