using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace LLM_Chatbot
{
    public class GeminiService
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(60)
        };

        public string ApiKey { get; set; }
        public string ModelId { get; set; }
        public string SystemInstruction { get; set; }

        public GeminiService(string apiKey = "", string modelId = "gemini-2.5-flash", string systemInstruction = "")
        {
            ApiKey = apiKey;
            ModelId = string.IsNullOrEmpty(modelId) ? "gemini-2.5-flash" : modelId;
            SystemInstruction = systemInstruction;
        }

        public static List<GeminiModelInfo> GetAvailableModels()
        {
            return new List<GeminiModelInfo>
            {
                new GeminiModelInfo { ModelId = "gemini-2.5-flash", DisplayName = "⚡ Gemini 2.5 Flash (En Hızlı & Dengeli)", Description = "En güncel ve yüksek hızlı model" },
                new GeminiModelInfo { ModelId = "gemini-2.5-pro", DisplayName = "🧠 Gemini 2.5 Pro (Gelişmiş Akıl Yürütme)", Description = "Karmaşık problemler ve derin analiz" },
                new GeminiModelInfo { ModelId = "gemini-1.5-flash", DisplayName = "⚡ Gemini 1.5 Flash", Description = "Hafif ve hızlı model" },
                new GeminiModelInfo { ModelId = "gemini-1.5-pro", DisplayName = "🧠 Gemini 1.5 Pro", Description = "Büyük bağlam ve yüksek muhakeme" }
            };
        }

        public static List<PersonaPreset> GetPersonaPresets()
        {
            return new List<PersonaPreset>
            {
                new PersonaPreset { Name = "🌟 Genel Yardımcı (Standart)", Instruction = "Sen yardımsever, nazik ve bilgili bir Türkçe yapay zekâ asistanısın. Kullanıcının sorularına net, doğru ve anlaşılır yanıtlar ver." },
                new PersonaPreset { Name = "💻 Kıdemli Yazılım Mimarı", Instruction = "Sen 15+ yıl deneyimli kıdemli bir yazılım mimarısın. Temiz kod (Clean Code), SOLID prensipleri, tasarım kalıpları ve en iyi uygulamalar doğrultusunda açıklamalar ve kod örnekleri sun." },
                new PersonaPreset { Name = "🌍 Çevirmen & Dil Uzmanı", Instruction = "Sen profesyonel bir çevirmen ve dilbilimcisin. Metinleri bağlama en uygun şekilde çevir ve kültürel nüansları açıkla." },
                new PersonaPreset { Name = "📝 Metin Yazarı & Editör", Instruction = "Sen yaratıcı bir içerik yazarı ve editörsün. Dilbilgisi kurallarına tam uyumlu, etkileyici ve akıcı metinler hazırla." },
                new PersonaPreset { Name = "🎓 Bilim & Matematik Hocası", Instruction = "Sen pedagojik anlatım gücü yüksek bir bilim insanısın. Karmaşık bilimsel ve matematiksel kavramları adım adım, örneklerle ve sade bir dille açıkla." }
            };
        }

        public async Task<string> GenerateResponseAsync(List<ChatMessage> chatHistory, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(ApiKey))
            {
                throw new InvalidOperationException("API Anahtarı tanımlı değil. Lütfen geçerli bir Google Gemini API anahtarı giriniz.");
            }

            string url = string.Format("https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent?key={1}", ModelId, ApiKey.Trim());

            var contentsList = new List<object>();

            foreach (var msg in chatHistory)
            {
                if (msg.Role == MessageRole.System)
                    continue;

                string role = msg.Role == MessageRole.User ? "user" : "model";
                contentsList.Add(new
                {
                    role = role,
                    parts = new[]
                    {
                        new { text = msg.Content }
                    }
                });
            }

            var requestPayload = new Dictionary<string, object>
            {
                { "contents", contentsList }
            };

            if (!string.IsNullOrWhiteSpace(SystemInstruction))
            {
                requestPayload.Add("system_instruction", new
                {
                    parts = new[]
                    {
                        new { text = SystemInstruction.Trim() }
                    }
                });
            }

            string jsonBody = JsonSerializer.Serialize(requestPayload);
            var httpContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            try
            {
                HttpResponseMessage response = await _httpClient.PostAsync(url, httpContent, cancellationToken);
                string responseBody = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(responseBody))
                {
                    JsonElement errorElement;
                    if (doc.RootElement.TryGetProperty("error", out errorElement))
                    {
                        string errorMessage = "Bilinmeyen API hatası";
                        JsonElement msgElement;
                        if (errorElement.TryGetProperty("message", out msgElement))
                        {
                            errorMessage = msgElement.GetString();
                        }

                        int statusCode = 0;
                        JsonElement codeElement;
                        if (errorElement.TryGetProperty("code", out codeElement))
                        {
                            statusCode = codeElement.GetInt32();
                        }

                        if (statusCode == 400 || statusCode == 403)
                        {
                            throw new Exception(string.Format("Geçersiz API Anahtarı veya İzin Hatası (HTTP {0}): {1}", statusCode, errorMessage));
                        }
                        else if (statusCode == 429)
                        {
                            throw new Exception(string.Format("İstek Kotası Aşıldı (HTTP 429): Çok fazla istek gönderildi. Lütfen birkaç saniye bekleyin.\n{0}", errorMessage));
                        }
                        else
                        {
                            throw new Exception(string.Format("API Hatası (HTTP {0}): {1}", statusCode, errorMessage));
                        }
                    }

                    JsonElement candidatesElement;
                    if (doc.RootElement.TryGetProperty("candidates", out candidatesElement) && candidatesElement.GetArrayLength() > 0)
                    {
                        var firstCandidate = candidatesElement[0];
                        JsonElement contentElement;
                        if (firstCandidate.TryGetProperty("content", out contentElement))
                        {
                            JsonElement partsElement;
                            if (contentElement.TryGetProperty("parts", out partsElement) && partsElement.GetArrayLength() > 0)
                            {
                                JsonElement textElement;
                                if (partsElement[0].TryGetProperty("text", out textElement))
                                {
                                    return textElement.GetString();
                                }
                            }
                        }
                    }

                    return "Model boş veya beklenen formatta olmayan bir yanıt döndürdü.";
                }
            }
            catch (TaskCanceledException)
            {
                throw new TimeoutException("Gemini API isteği zaman aşımına uğradı (60 saniye). Lütfen internet bağlantınızı kontrol edip tekrar deneyin.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Ağ Bağlantı Hatası: Sunucuya erişilemiyor. İnternet bağlantınızı kontrol edin. Detay: " + ex.Message, ex);
            }
        }
    }
}
