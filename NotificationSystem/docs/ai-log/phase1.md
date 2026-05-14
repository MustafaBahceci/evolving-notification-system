# Phase 1 AI Log

## Prompt

Bu C# bildirim sistemi kodunda nesne oluşturma sorumluluğunu daha esnek hale getirmek için hangi creational design pattern kullanılabilir? Factory Method uygun olur mu?

## AI Yanıt Özeti

AI, mevcut yapıda bildirim türlerinin if-else bloklarıyla kontrol edildiğini ve nesne oluşturma sorumluluğunun merkezi ama esnek olmayan bir yapıda olduğunu belirtti. Bu problem için Factory Method örüntüsünün uygun olabileceğini söyledi.

## Benim Uyguladığım Çözüm

Factory Method örüntüsünü uyguladım. Email, SMS ve Push bildirimlerini ayrı sınıflara ayırdım. Tüm sınıflar INotification arayüzünü uygulamaktadır.

NotificationFactory sınıfı, gelen bildirim türüne göre uygun nesneyi oluşturmaktadır.

## Neden Bu Çözümü Seçtim?

Bu çözüm sayesinde Program.cs içinde bildirim sınıflarını doğrudan oluşturma ihtiyacı azaldı. Nesne oluşturma sorumluluğu NotificationFactory sınıfına taşındı.

## AI Çözümünden Farkım

AI'ın önerisini doğrudan kopyalamadım. Kendi projemdeki Email, SMS ve Push bildirim türlerine göre sınıfları kendim oluşturdum ve kodu çalıştırarak test ettim.