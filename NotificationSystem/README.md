# Evrimleşen Bildirim Sistemi

## Konu Seçimi

**Seçilen konu:** A — Bildirim Sistemi

Bu konuyu seçmemin nedeni, farklı bildirim türlerinin başlangıçta tek bir sınıfta ve if-else kontrolleriyle 
yönetilmesinin tasarım problemlerini net göstermesidir. Bildirim türleri arttıkça kodun bakımının zorlaşması; 
tasarım örüntülerinin faydasını gözlemlemek için uygun bir yapı oluşturmaktadır.

---

## Proje Hakkında

Bu proje, Yazılım Tasarım Örüntüleri dersi bireysel ödevi kapsamında geliştirilmektedir.

Projede başlangıçta kötü tasarlanmış bir bildirim sistemi oluşturulacak, ardından sistem:
- Creational Patterns
- Structural Patterns
- Behavioral Patterns

kullanılarak aşamalı şekilde geliştirilecektir.

---

## Kullanılan Tasarım Örüntüleri

### Creational Pattern
- Factory Method

### Structural Patterns
- Facade
- Decorator

### Behavioral Patterns
- Strategy
- Observer

---

## Nasıl Çalıştırılır?

Projeyi çalıştırmak için:

```bash
dotnet run

NotificationSystem
├── Program.cs
├── INotification.cs
├── NotificationFactory.cs
├── NotificationFacade.cs
├── NotificationDecorator.cs
├── LoggingNotificationDecorator.cs
├── ISendingStrategy.cs
├── NotificationContext.cs
├── INotificationObserver.cs
├── NotificationSubject.cs
├── docs/
│   ├── ai-log/
│   └── diagrams/
└── .github/workflows/ci.yml