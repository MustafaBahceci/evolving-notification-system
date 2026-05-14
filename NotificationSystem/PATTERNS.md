# Kullanılan Tasarım Örüntüleri

---

# Factory Method

## Nerede Kullanıldı?

Bildirim nesnelerinin oluşturulması sürecinde kullanıldı.

`NotificationFactory` sınıfı üzerinden:
- EmailNotification
- SmsNotification
- PushNotification

nesneleri oluşturulmaktadır.

---

## Neden Kullanıldı?

Başlangıçta bildirim türleri if-else blokları ile kontrol ediliyordu. Yeni bir bildirim tipi eklendiğinde 
mevcut kod değiştirilmek zorundaydı.

Factory Method kullanılarak nesne oluşturma işlemi merkezi hale getirildi.

---

## Kazanımlar

- Kod tekrarının azaltılması
- Genişletilebilir yapı
- Daha temiz sorumluluk dağılımı
- Open/Closed Principle uyumu

---

# Facade

## Nerede Kullanıldı?

Bildirim gönderme işlemlerini tek bir merkezden yönetmek için NotificationFacade sınıfı oluşturuldu.

## Neden Kullanıldı?

Program.cs içinde nesne oluşturma ve bildirim gönderme işlemleri doğrudan yapılıyordu. Facade ile bu karmaşıklık gizlendi.

## Kazanımlar

- Daha sade kullanım
- Daha okunabilir ana program
- Bağımlılıkların azaltılması

---

# Decorator

## Nerede Kullanıldı?

Bildirim gönderme işlemine loglama özelliği eklemek için LoggingNotificationDecorator sınıfı oluşturuldu.

## Neden Kullanıldı?

Mevcut bildirim sınıflarını değiştirmeden ek davranış kazandırmak amaçlandı.

## Kazanımlar

- Açık/Kapalı Prensibi uyumu
- Esnek genişletme
- Ek özelliklerin kolay eklenebilmesi

---

# Strategy

## Nerede Kullanıldı?

Farklı bildirim gönderme davranışlarını yönetmek için kullanıldı.

`ISendingStrategy` arayüzü oluşturuldu ve bu arayüzü uygulayan iki farklı strateji yazıldı:

- FastSendingStrategy
- SecureSendingStrategy

## Neden Kullanıldı?

Gönderim davranışını sabit kodlamak yerine değiştirilebilir hale getirmek için kullanıldı.

## Kazanımlar

- Davranışlar birbirinden ayrıldı
- Yeni gönderim stratejileri kolayca eklenebilir hale geldi
- Açık/Kapalı Prensibi desteklendi

---

# Observer

## Nerede Kullanıldı?

Bildirim gönderildiğinde farklı nesnelerin haberdar edilmesi için kullanıldı.

`NotificationSubject` sınıfı observer nesnelerini yönetmektedir.

Kullanılan observer sınıfları:

- AdminObserver
- LogObserver

## Neden Kullanıldı?

Bildirim gönderildikten sonra loglama, admin bilgilendirme veya analiz gibi ek işlemlerin sisteme gevşek bağlı şekilde eklenmesi amaçlandı.

## Kazanımlar

- Nesneler arası gevşek bağlılık
- Yeni observer ekleme kolaylığı
- Mevcut kodu bozmadan yeni davranış ekleme