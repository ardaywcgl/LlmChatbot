<div align="center">

# 🤖 C# Windows Forms LLM Chatbot (Google Gemini 2.5 Flash & Pro)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Google Gemini](https://img.shields.io/badge/Google%20Gemini-2.5%20Flash%20%2F%20Pro-4285F4?style=for-the-badge&logo=google&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Platform-Windows_Desktop-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![Theme](https://img.shields.io/badge/Theme-Modern_Dark-181825?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

<p align="center">
  <b>Google Gemini 2.5 Flash & Pro</b> modellerini destekleyen, çok turlu (multi-turn) sohbet geçmişi hafızasına, dinamik sistem rolü (persona) seçimine ve modern karanlık temaya sahip profesyonel <b>C# Windows Forms</b> masaüstü yapay zekâ uygulaması.
</p>

</div>

---

## 📌 İçindekiler
- [📖 Proje Hakkında](#-proje-hakkında)
- [✨ Gelişmiş Özellikler](#-gelişmiş-özellikler)
- [🏗️ Mimari ve Tasarım](#️-mimari-ve-tasarım)
- [🛠️ Kullanılan Teknolojiler ve Bağımlılıklar](#️-kullanılan-teknolojiler-ve-bağımlılıklar)
- [📁 Proje Dizin Yapısı](#-proje-dizin-yapısı)
- [🚀 Kurulum ve Çalıştırma](#-kurulum-ve-çalıştırma)
- [⚙️ Kullanım ve Özellikler Rehberi](#️-kullanım-ve-özellikler-rehberi)
- [🛡️ Güvenlik ve API Anahtarı Yönetimi](#️-güvenlik-ve-api-anahtarı-yönetimi)
- [🤝 Katkıda Bulunma](#-katkıda-bulunma)
- [📄 Lisans](#-lisans)

---

## 📖 Proje Hakkında

Bu proje, C# ve .NET Framework 4.8 üzerinde geliştirilmiş, son nesil **Google Gemini REST API** (`gemini-2.5-flash`, `gemini-2.5-pro`, `gemini-1.5-flash`, `gemini-1.5-pro`) ile doğrudan haberleşen zenginleştirilmiş bir masaüstü sohbet uygulamasıdır.

Kullanıcı ile yapay zekâ arasındaki mesajları renkli ve zaman damgalı formatta görselleştirir, konuşma geçmişini koruyarak bağlamı kaybetmez ve gelişmiş hata yakalama ile kesintisiz bir deneyim sunar.

---

## ✨ Gelişmiş Özellikler

- **⚡ Çoklu Model Seçimi:**
  - `⚡ Gemini 2.5 Flash`: Yüksek hız, düşük gecikme ve dengeli muhakeme (Varsayılan).
  - `🧠 Gemini 2.5 Pro`: Derin akıl yürütme, karmaşık problemler ve detaylı analizler.
  - `⚡ Gemini 1.5 Flash`: Hafif ve hızlı görevler için ideal.
  - `🧠 Gemini 1.5 Pro`: Geniş bağlam ve güçlü analiz desteği.
- **🎭 Sistem Rolleri ve Kişilikler (System Personas):**
  - 🌟 *Genel Yardımcı (Standart)*
  - 💻 *Kıdemli Yazılım Mimarı (Clean Code & Mimari Rehberlik)*
  - 🌍 *Çevirmen & Dil Uzmanı*
  - 📝 *Metin Yazarı & Editör*
  - 🎓 *Bilim & Matematik Hocası*
- **🔑 Kolay API Anahtarı Yönetimi:**
  - Arayüz üzerinden tek tıkla API anahtarı girme/değiştirme diyaloğu (`ApiKeyDialog`).
  - Şifreli parola maskeleme (`*`) ve Google AI Studio hızlı erişim linki.
  - API anahtarını yerel kullanıcı ayarlarında (`Settings.Default`) güvenle saklama veya `GEMINI_API_KEY` ortam değişkenini otomatik algılama.
- **🎨 Modern Karanlık Tema (Catppuccin / Slate Dark UI):**
  - Göz yormayan koyu renk paleti (`#181825`, `#1E1E2E`, `#313244`).
  - Kullanıcı mesajları için mavi/cyan başlıklar, bot yanıtları için yeşil başlıklar ve hassas zaman damgaları (`[14:35:12]`).
- **💾 Sohbeti Dışa Aktarma (Export):**
  - Tek tıkla tüm sohbet geçmişini temiz bir biçimlendirmeyle **Markdown (`.md`)** veya **Metin (`.txt`)** dosyası olarak kaydetme.
- **🗑️ Sohbet Hafızasını Sıfırlama:**
  - Modelin hafızasını ve ekranı temizleyen onaylı sohbet sıfırlama butonu.
- **⌨️ Ergonomik Klavye Kısayolları:**
  - `Enter`: Mesajı gönderir.
  - `Shift + Enter`: Yeni satıra geçer.
  - `Ctrl + C` / `Ctrl + A`: Kopyalama ve tümünü seçme.
- **📋 Zengin Sağ Tık Menüsü (Context Menu):**
  - Seçili metni kopyalama, tümünü seçme, sohbeti temizleme veya dışa aktarma seçenekleri.
- **🛡️ Sağlam Hata Yönetimi & Durum Çubuğu (StatusStrip):**
  - Bağlantı durumu (`🟢 Hazır`, `⏳ Gemini yanıt oluşturuyor...`, `🔴 Hata`), mesaj sayacı ve aktif model göstergesi.
  - Kota aşımı (HTTP 429), geçersiz anahtar (HTTP 400/403) ve ağ kopması durumlarında açıklayıcı bildirimler.

---

## 🏗️ Mimari ve Tasarım

```
┌──────────────────────────────────────────────────────────────┐
│                    Windows Forms UI                          │
│  [Header: Model + Sistem Rolü + API Key + Temizle + Kaydet]  │
│  [RichTextBox: Renkli, Zaman Damgalı Mesaj Balonları]        │
│  [Footer: Giriş Alanı + Gönder Butonu + Durum Çubuğu]        │
└──────────────────────────────┬───────────────────────────────┘
                               │ Kullanıcı Girdisi (Event-driven)
                               ▼
┌──────────────────────────────────────────────────────────────┐
│                   FrmChatbot Controller                      │
│  - UI Durumunu Yönetir (Busy State / Animasyon / Sayaçlar)   │
│  - List<ChatMessage> ile Sohbet Geçmişini Tutar             │
└──────────────────────────────┬───────────────────────────────┘
                               │ Async Görev Çağrısı
                               ▼
┌──────────────────────────────────────────────────────────────┐
│                   GeminiService (API Layer)                  │
│  - static readonly HttpClient (Keep-Alive & 60s Timeout)     │
│  - System Instruction + Contents JSON Serileştirme           │
│  - Hata Kodları & JSON Yanıt Ayrıştırma (System.Text.Json)   │
└──────────────────────────────┬───────────────────────────────┘
                               │ HTTPS POST
                               ▼
┌──────────────────────────────────────────────────────────────┐
│              Google Generative Language API                  │
│      https://generativelanguage.googleapis.com/...           │
└──────────────────────────────────────────────────────────────┘
```

---

## 🛠️ Kullanılan Teknolojiler ve Bağımlılıklar

| Bileşen | Sürüm | Açıklama |
| :--- | :--- | :--- |
| **C#** | 7.3+ / 8.0 | Uygulama programlama dili |
| **.NET Framework** | 4.8 | Masaüstü çalışma zamanı ve Windows Forms çatısı |
| **System.Text.Json** | 10.0.1 | Yüksek hızlı JSON serileştirme ve DOM tabanlı okuma |
| **System.Net.Http** | Dahili | REST API asenkron HTTP haberleşmesi |
| **System.Memory & Buffers** | 4.6.3 | Optimize bellek yönetimi |

---

## 📁 Proje Dizin Yapısı

```text
LlmChatbot/
├── .gitignore                      # Git temizlik kuralları (bin, obj, .vs vb.)
├── README.md                       # Kapsamlı proje dokümantasyonu
└── Chatbot-LLM-/
    ├── LLM Chatbot.sln             # Visual Studio Çözüm Dosyası
    └── LLM Chatbot/
        ├── App.config              # .NET Framework yapılandırması
        ├── ApiKeyDialog.cs         # API Anahtarı giriş ve yönetim penceresi
        ├── Form1.cs                # Ana form mantığı, olaylar ve zengin UI kontrolü
        ├── Form1.Designer.cs       # Modern koyu tema WinForms arayüz tasarımı
        ├── Form1.resx              # Form kaynak dosyası
        ├── GeminiService.cs        # Google Gemini REST API servis katmanı
        ├── Models.cs               # ChatMessage, GeminiModelInfo ve Persona modelleri
        ├── LLM Chatbot.csproj      # MSBuild proje dosyası
        ├── Program.cs              # Uygulama başlangıç noktası (Main)
        ├── packages.config         # NuGet bağımlılıkları
        └── Properties/
            ├── AssemblyInfo.cs     # Derleme bilgileri
            ├── Settings.settings   # Kalıcı API anahtarı ayarları
            └── Settings.Designer.cs
```

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- **Windows 10 / 11**
- **Visual Studio 2019 / 2022** veya **.NET Framework 4.8 SDK**
- **Google Gemini API Anahtarı** ([Google AI Studio](https://aistudio.google.com/app/apikey) üzerinden ücretsiz temin edilebilir).

### Adım Adım Kurulum

1. **Depoyu Klonlayın:**
   ```bash
   git clone https://github.com/ardaywcgl/LlmChatbot.git
   cd LlmChatbot
   ```

2. **Çözümü Visual Studio ile Açın:**
   `Chatbot-LLM-/LLM Chatbot.sln` dosyasını açın.

3. **NuGet Paketlerini Geri Yükleyin:**
   - Visual Studio menüsünden: **Tools > NuGet Package Manager > Restore NuGet Packages for Solution**

4. **Uygulamayı Başlatın (`F5`):**
   - Projeyi çalıştırdığınızda açılan pencerede üst menüdeki **🔑 API Key** butonuna tıklayarak anahtarınızı girin ve **Kaydet**'e basın.
   - Anahtarınız yerel kullanıcı ayarlarınızda saklanır; her açılışta tekrar girmeniz gerekmez.

---

## ⚙️ Kullanım ve Özellikler Rehberi

### 1. Sohbet Etme
Mesaj kutusuna sorunuzu yazıp `Enter` tuşuna veya `GÖNDER ➤` butonuna basın. Model yanıtlarken arayüz kilitlenmez, durum çubuğunda `⏳ Gemini yanıt oluşturuyor...` bilgisi görüntülenir.

### 2. Model ve Rol Değiştirme
- Üstteki **Model** açılır kutusundan `Gemini 2.5 Flash` (hızlı) veya `Gemini 2.5 Pro` (ileri seviye akıl yürütme) modellerini seçebilirsiniz.
- **Sistem Rolü** kutusundan asistanın uzmanlık alanını (örneğin *Kıdemli Yazılım Mimarı* veya *Çevirmen*) anında belirleyebilirsiniz.

### 3. Sohbeti Dışa Aktarma
Konuşmanızı arşivlemek veya paylaşmak için üstteki **💾 Kaydet** butonuna basın. Uygulama, sohbetinizi başlıklar, zaman damgaları ve model bilgisi ile biçimlendirilmiş bir **Markdown (`.md`)** dosyası olarak kaydeder.

---

## 🛡️ Güvenlik ve API Anahtarı Yönetimi

> [!TIP]
> **Ortam Değişkeni Desteği:** İsterseniz API anahtarınızı Windows Ortam Değişkenlerine ekleyebilirsiniz:
> - Değişken Adı: `GEMINI_API_KEY`
> - Değer: `AIzaSy...`
> 
> Uygulama açılışta öncelikle `GEMINI_API_KEY` ortam değişkenini arar; bulamazsa yerel ayarlara bakar.

---

## 🤝 Katkıda Bulunma

1. Depoyu forklayın (`Fork`).
2. Özellik dalınızı oluşturun (`git checkout -b feature/HarikaOzellik`).
3. Değişikliklerinizi commit edin (`git commit -m 'feat: Yeni özellik eklendi'`).
4. Dalınıza push yapın (`git push origin feature/HarikaOzellik`).
5. Bir **Pull Request** gönderin.

---

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) altında sunulmaktadır.
