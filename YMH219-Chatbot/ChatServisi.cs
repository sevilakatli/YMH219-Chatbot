using System;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Chatbot
{
    public class SohbetMesaji
    {
        public string Rol { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
    }

    public class ChatServisi
    {
        private readonly HttpClient _httpClient;
        private readonly List<SohbetMesaji> _gecmis;
        private readonly string _apiKey;
        private readonly string _model;

        public ChatServisi(string apiKey, string model = "gemini-2.5-flash", string? sistemTalimati = null)
        {
            _apiKey = apiKey ?? string.Empty;
            _model = model;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            _gecmis = new List<SohbetMesaji>();

            if (!string.IsNullOrWhiteSpace(sistemTalimati))
            {
                _gecmis.Add(new SohbetMesaji { Rol = "user", Icerik = $"[Sistem Talimatı]: {sistemTalimati}" });
                _gecmis.Add(new SohbetMesaji { Rol = "model", Icerik = "Anlaşıldı, bu role göre yanıt vereceğim." });
            }
        }

        public IReadOnlyList<SohbetMesaji> Gecmis => _gecmis.AsReadOnly();

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
                return "Lütfen boş olmayan bir mesaj yazın.";

            if (string.IsNullOrWhiteSpace(_apiKey) || _apiKey == "BURAYA_API_ANAHTARINI_YAZ")
                return "API anahtarı tanımlanmamış. Ortam değişkeni veya ayar üzerinden geçerli bir anahtar girin.";

            _gecmis.Add(new SohbetMesaji { Rol = "user", Icerik = kullaniciMesaji });

            try
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

                var contents = new List<object>();
                foreach (var m in _gecmis)
                {
                    contents.Add(new
                    {
                        role = m.Rol,
                        parts = new[] { new { text = m.Icerik } }
                    });
                }

                var payload = new { contents };
                string jsonGirdi = JsonSerializer.Serialize(payload);
                using var content = new StringContent(jsonGirdi, Encoding.UTF8, "application/json");

                using HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                string jsonCikti = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _gecmis.RemoveAt(_gecmis.Count - 1);
                    return $"Servis hatası ({(int)response.StatusCode}): {response.ReasonPhrase}";
                }

                using JsonDocument doc = JsonDocument.Parse(jsonCikti);
                var root = doc.RootElement;

                if (root.TryGetProperty("candidates", out var candidates) &&
                    candidates.GetArrayLength() > 0 &&
                    candidates[0].TryGetProperty("content", out var respContent) &&
                    respContent.TryGetProperty("parts", out var parts) &&
                    parts.GetArrayLength() > 0 &&
                    parts[0].TryGetProperty("text", out var textElement))
                {
                    string botYaniti = textElement.GetString() ?? string.Empty;
                    _gecmis.Add(new SohbetMesaji { Rol = "model", Icerik = botYaniti });
                    return botYaniti;
                }

                _gecmis.RemoveAt(_gecmis.Count - 1);
                return "Yanıt ayrıştırılamadı.";
            }
            catch (TaskCanceledException)
            {
                _gecmis.RemoveAt(_gecmis.Count - 1);
                return "İstek zaman aşımına uğradı. İnternet bağlantını kontrol et.";
            }
            catch (HttpRequestException ex)
            {
                _gecmis.RemoveAt(_gecmis.Count - 1);
                return $"Ağ bağlantı hatası: {ex.Message}";
            }
            catch (Exception ex)
            {
                _gecmis.RemoveAt(_gecmis.Count - 1);
                return $"Beklenmeyen hata: {ex.Message}";
            }
        }
    }
}