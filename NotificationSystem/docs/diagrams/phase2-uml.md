# Phase 2 UML Diagram

```mermaid
classDiagram

class INotification {
    +Send(string target, string message)
}

class EmailNotification
class SmsNotification
class PushNotification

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

INotification <|.. EmailNotification
INotification <|.. SmsNotification
INotification <|.. PushNotification

INotification <|.. NotificationDecorator
NotificationDecorator <|-- LoggingNotificationDecorator

NotificationFactory --> INotification
NotificationFacade --> NotificationFactory
NotificationDecorator --> INotification
```