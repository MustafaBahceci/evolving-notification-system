# Başlangıç Kodundaki Tasarım Problemleri

## 1. God Class Problemi

Tüm bildirim işlemleri tek bir sınıf içinde yapılmaktadır. Bu durum sınıfın fazla sorumluluk almasına neden olmaktadır.

---

## 2. if-else Zinciri Kullanımı

Bildirim türleri if-else blokları ile kontrol edilmektedir. Yeni bir bildirim tipi eklendiğinde mevcut kod 
değiştirilmek zorundadır.

---

## 3. Open/Closed Principle İhlali

Sistem yeni bildirim türlerine açık değildir. Yeni özellik eklemek için mevcut sınıf değiştirilmektedir.

---

## 4. Kod Tekrarı

Her bildirim türünde benzer Console.WriteLine işlemleri tekrar edilmektedir. Bu durum bakım maliyetini artırmaktadır.

---

## 5. Esnek Olmayan Yapı

Bildirim gönderme mantığı doğrudan NotificationService sınıfına bağımlıdır. Farklı servis sağlayıcıları
kolayca eklenememektedir.

---

# AI Analizi Karşılaştırması

## AI'ın Tespit Ettiği Problemler

- God Class problemi
- if-else bağımlılığı
- SOLID prensibi ihlalleri
- Genişletilebilirlik sorunu

## Benim Tespit Ettiğim Problemler

- Tek sınıfa fazla sorumluluk yüklenmesi
- Yeni bildirim türü eklemenin zor olması
- Kod tekrarları
- Bakım maliyetinin yüksek olması

## Karşılaştırma

AI analizi ile benim analizim büyük ölçüde benzer sonuçlar vermiştir. 
Ancak kendi incelememde özellikle bakım maliyeti ve kod tekrarına daha fazla odaklandım.