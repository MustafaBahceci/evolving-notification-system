# Phase 3 UML Diagram

```mermaid
classDiagram

class INotification {
    +Send(string target, string message)
}

class NotificationFactory {
    +CreateNotification(string type)
}

class NotificationFacade {
    +SendNotification(string type, string target, string message)
}

class NotificationDecorator {
    <<abstract>>
    -notification : INotification
    +Send(string target, string message)
}

class LoggingNotificationDecorator {
    +Send(string target, string message)
}

class ISendingStrategy {
    <<interface>>
    +Send(string target, string message)
}

class FastSendingStrategy
class SecureSendingStrategy

class NotificationContext {
    -strategy : ISendingStrategy
    +ExecuteStrategy(string target, string message)
}

class INotificationObserver {
    <<interface>>
    +Update(string message)
}

class AdminObserver
class LogObserver

class NotificationSubject {
    -observers : List
    +AddObserver(observer)
    +NotifyObservers(message)
}

INotification <|.. NotificationDecorator
NotificationDecorator <|-- LoggingNotificationDecorator

ISendingStrategy <|.. FastSendingStrategy
ISendingStrategy <|.. SecureSendingStrategy

NotificationContext --> ISendingStrategy

INotificationObserver <|.. AdminObserver
INotificationObserver <|.. LogObserver

NotificationSubject --> INotificationObserver
```