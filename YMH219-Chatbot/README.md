# YMH219-Chatbot

Nesne Tabanlı Programlama (YMH 219) dersi kapsamında geliştirilmiş, büyük dil modeli (LLM) destekli Windows Forms sohbet botu uygulamasıdır.

## Kullanılan Teknolojiler ve Paketler
- C# / .NET Windows Forms
- `System.Net.Http` (`HttpClient`) ve `System.Text.Json`
- Bulut tabanlı LLM API servisi

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarına klonla (`git clone`).
2. `YMH219-Chatbot` çözüm dosyasını Visual Studio ile aç.
3. API anahtarını kaynak koda gömmeden `GEMINI_API_KEY` ortam değişkenine tanımla.
4. Projeyi derle ve çalıştır.

## Uygulamanın Temel Özellikleri
- Asenkron (`async/await`) mesaj gönderimi ve yanıt alma
- Konuşma geçmişini koleksiyonda tutarak bağlam koruma
- Sohbet mantığının `ChatServisi` sınıfında kapsüllenmesi
- Ağ/servis hatalarında uygulama çökmeden anlaşılır geri bildirim
- Sistem talimatı ve `/temizle` ile geçmiş temizleme desteği

## Ekran Görüntüleri
- Ekran görüntüsü 1: *(Görsel yolunu ekle)*
- Ekran görüntüsü 2: *(Görsel yolunu ekle)*

## Bilinen Sınırlamalar ve Geliştirme Notları
- Aktif internet bağlantısı ve geçerli bir API anahtarı gerektirir.

## Öğrenci Bilgileri
- Ad Soyad: Nesibe Sevil AKATLI
- Öğrenci Numarası: 260541115