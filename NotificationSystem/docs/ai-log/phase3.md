# Phase 3 AI Log

## Pair Programming Özeti

Bu fazda AI ile Behavioral Design Pattern seçimi üzerine çalıştım. Bildirim sisteminde hangi davranışsal örüntülerin uygun olabileceğini tartıştım.

## Tartışılan Örüntüler

- Strategy
- Observer
- Command
- Chain of Responsibility

## AI Yanıt Özeti

AI, gönderim davranışlarını değiştirmek için Strategy örüntüsünün uygun olduğunu belirtti. Ayrıca bildirim gönderildikten sonra farklı sistemlerin haberdar edilmesi için Observer örüntüsünü önerdi.

## Benim Uyguladığım Çözüm

Strategy örüntüsü için ISendingStrategy arayüzünü oluşturdum. FastSendingStrategy ve SecureSendingStrategy sınıfları ile farklı gönderim davranışları tanımladım.

Observer örüntüsü için INotificationObserver arayüzünü, AdminObserver ve LogObserver sınıflarını oluşturdum. NotificationSubject sınıfı ile observer nesnelerini yönettim.

## AI Olmadan Bu Faz Ne Kadar Sürerdi?

AI olmadan bu fazın daha uzun süreceğini düşünüyorum. Özellikle hangi davranışsal örüntülerin projeye uygun olduğunu seçmek daha fazla araştırma gerektirirdi.

## AI Beni Nerede Yanılttı?

AI bazı alternatif örüntüleri de önerdi ancak hepsi bu proje için gerekli değildi. Örneğin Command örüntüsü bu aşamada fazla karmaşık kalacağı için tercih edilmedi.