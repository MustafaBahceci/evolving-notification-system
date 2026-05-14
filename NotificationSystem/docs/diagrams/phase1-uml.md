# Phase 1 UML Diagram

```mermaid
classDiagram

class INotification {
    +Send(string target, string message)
}

class EmailNotification {
    +Send(string target, string message)
}

class SmsNotification {
    +Send(string target, string message)
}

class PushNotification {
    +Send(string target, string message)
}

class NotificationFactory {
    +CreateNotification(string type)
}

INotification <|.. EmailNotification
INotification <|.. SmsNotification
INotification <|.. PushNotification

NotificationFactory --> INotification
```