# YMH219 - LLM Sohbet Botu

C# (.NET) Windows Forms kullanılarak geliştirilmiş, sohbet geçmişi tutabilen ve hata yönetimi içeren sohbet botu uygulaması.

## Bağlantılar
- **GitHub Deposu:** https://github.com/sevilakatli/YMH219-Chatbot
- **GitHub Profili:** https://github.com/sevilakatli

## Özellikler
- Sage Green / Pastel tema ile Windows Forms arayüzü
- Asenkron API isteği ve sohbet geçmişi yönetimi (`MesajGonderAsync`, `GecmisiTemizle`)
- API anahtarının ortam değişkeni üzerinden okunması (kod içine gömülmeden)
- HTTP/API hatalarının yakalanıp arayüzde anlamlı mesajla gösterilmesi

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarına klonla veya indir ve `YMH219-Chatbot` çözümünü Visual Studio ile aç.
2. Windows Ortam Değişkenleri'ne `GROQ_API_KEY` kullanıcı değişkenini ekleyip değerine API anahtarını gir.
3. Visual Studio'yu yeniden başlat ve **F5** ile uygulamayı çalıştır.

## Ekran Görüntüleri

### 1. Çalışmayan Ekran
![Çalışmayan Ekran](ekran1-calisma.png)

### 2. 403 Hata Ekranı
![403 Servis Hatası](ekran2-calisma.png)

### 3. Çalışan Ekran
![Çalışan Sohbet Botu](ekran3-calisma.png)yy19-Chatbot
