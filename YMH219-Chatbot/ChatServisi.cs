using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Chatbot
{
    public class ChatServisi : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private string _model;
        private readonly List<Dictionary<string, string>> _gecmis;

        private const string ChatEndpointUrl = "https://api.groq.com/openai/v1/chat/completions";
        private const string ModelsEndpointUrl = "https://api.groq.com/openai/v1/models";

        public ChatServisi(string model = "")
        {
            _model = model;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            _gecmis = new List<Dictionary<string, string>>();

            _apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY", EnvironmentVariableTarget.User)
                      ?? Environment.GetEnvironmentVariable("GROQ_API_KEY", EnvironmentVariableTarget.Process)
                      ?? string.Empty;
        }

        public bool ApiAnahtariVarMi()
        {
            return !string.IsNullOrWhiteSpace(_apiKey);
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }

        private async Task<List<string>> ModelleriGetirAsync()
        {
            var sonuc = new List<string>();
            using var req = new HttpRequestMessage(HttpMethod.Get, ModelsEndpointUrl);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey.Trim());

            using HttpResponseMessage resp = await _httpClient.SendAsync(req);
            if (!resp.IsSuccessStatusCode)
            {
                return sonuc;
            }

            string json = await resp.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);

            if (doc.RootElement.TryGetProperty("data", out JsonElement data) && data.ValueKind == JsonValueKind.Array)
            {
                foreach (JsonElement item in data.EnumerateArray())
                {
                    if (item.TryGetProperty("id", out JsonElement idProp))
                    {
                        string? id = idProp.GetString();
                        if (!string.IsNullOrWhiteSpace(id))
                        {
                            sonuc.Add(id);
                        }
                    }
                }
            }

            return sonuc;
        }

        private async Task<string?> TekModelleIstekAtAsync(string modelId, List<Dictionary<string, string>> mesajlar)
        {
            var payload = new
            {
                model = modelId,
                messages = mesajlar,
                temperature = 0.7
            };

            string jsonBody = JsonSerializer.Serialize(payload);

            using var request = new HttpRequestMessage(HttpMethod.Post, ChatEndpointUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey.Trim());
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            string responseText = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(responseText);

            if (doc.RootElement.TryGetProperty("choices", out JsonElement choices) &&
                choices.GetArrayLength() > 0 &&
                choices[0].TryGetProperty("message", out JsonElement message) &&
                message.TryGetProperty("content", out JsonElement content))
            {
                string? yanit = content.GetString()?.Trim();
                if (!string.IsNullOrWhiteSpace(yanit) && !double.TryParse(yanit, out _))
                {
                    return yanit;
                }
            }

            return null;
        }

        public async Task<string> MesajGonderAsync(string kullaniciMesaji)
        {
            if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            {
                return "Lütfen boş olmayan bir mesaj yazın.";
            }

            if (!ApiAnahtariVarMi())
            {
                return "GROQ_API_KEY ortam değişkeni bulunamadı. Lütfen yeni bir ortam değişkeni ekleyip Visual Studio'yu yeniden başlatın.";
            }

            var adayMesajlar = new List<Dictionary<string, string>>(_gecmis)
            {
                new Dictionary<string, string>
                {
                    { "role", "user" },
                    { "content", kullaniciMesaji.Trim() }
                }
            };

            try
            {
                if (!string.IsNullOrWhiteSpace(_model))
                {
                    string? mevcutYanit = await TekModelleIstekAtAsync(_model, adayMesajlar);
                    if (!string.IsNullOrWhiteSpace(mevcutYanit))
                    {
                        _gecmis.Add(adayMesajlar.Last());
                        _gecmis.Add(new Dictionary<string, string> { { "role", "assistant" }, { "content", mevcutYanit } });
                        return mevcutYanit;
                    }
                }

                List<string> tumModeller = await ModelleriGetirAsync();
                if (tumModeller.Count == 0)
                {
                    return "Model listesi alınamadı. API anahtarını kontrol edin.";
                }

                var oncelikli = tumModeller
                    .Where(m => !m.Contains("embed", StringComparison.OrdinalIgnoreCase) &&
                                !m.Contains("whisper", StringComparison.OrdinalIgnoreCase) &&
                                !m.Contains("guard", StringComparison.OrdinalIgnoreCase) &&
                                !m.Contains("tts", StringComparison.OrdinalIgnoreCase))
                    .Concat(tumModeller)
                    .Distinct()
                    .ToList();

                foreach (string adayModel in oncelikli)
                {
                    string? yanit = await TekModelleIstekAtAsync(adayModel, adayMesajlar);
                    if (!string.IsNullOrWhiteSpace(yanit))
                    {
                        _model = adayModel;
                        _gecmis.Add(adayMesajlar.Last());
                        _gecmis.Add(new Dictionary<string, string> { { "role", "assistant" }, { "content", yanit } });
                        return yanit;
                    }
                }

                return $"Metin üreten uygun model bulunamadı. Modeller: {string.Join(", ", tumModeller.Take(8))}";
            }
            catch (TaskCanceledException)
            {
                return "Bağlantı zaman aşımına uğradı.";
            }
            catch (HttpRequestException ex)
            {
                return $"Ağ bağlantı hatası: {ex.Message}";
            }
            catch (Exception ex)
            {
                return $"Beklenmeyen hata: {ex.Message}";
            }
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}