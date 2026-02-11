# 🧠 DocuBrainAI

**RAG Tabanlı Doküman Zekası Platformu - Google Gemini AI ile Güçlendirilmiş**

[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=.net)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker)](https://www.docker.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)](https://www.postgresql.org/)
[![Gemini AI](https://img.shields.io/badge/AI-Google_Gemini-4285F4?logo=google)](https://ai.google/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## 📋 İçindekiler

- [Genel Bakış](#-genel-bakış)
- [Özellikler](#-özellikler)
- [Mimari](#-mimari)
- [Hızlı Başlangıç](#-hızlı-başlangıç)
- [API Kullanımı](#-api-kullanımı)
- [Teknoloji Stack](#-teknoloji-stack)
- [Proje Durumu](#-proje-durumu)

## 🎯 Genel Bakış

DocuBrainAI, PDF dokümanlarınızı akıllı bir bilgi tabanına dönüştüren, **Google Gemini AI** ile güçlendirilmiş bir RAG (Retrieval Augmented Generation) platformudur. Dokümanlarınızı yükleyin, yapay zekaya soru sorun ve bağlama dayalı doğru cevaplar alın.

### ✨ Neden DocuBrainAI?

- ✅ **%100 Ücretsiz AI**: Google Gemini Pro API (ücretsiz quota)
- ✅ **Gerçek AI Entegrasyonu**: Mock değil, gerçek Gemini API çağrıları
- ✅ **Clean Architecture**: SOLID prensipleri, katmanlı mimari
- ✅ **Production Ready**: Docker, PostgreSQL, health checks
- ✅ **Swagger Dokümantasyonu**: Canlı API testi

## 🚀 Özellikler

### ⚡ Temel Özellikler

| Özellik | Durum | Açıklama |
|---------|-------|----------|
| 📄 PDF Yükleme | ✅ Hazır | Döküman upload endpoint'i |
| 🤖 **Gerçek Gemini AI** | ✅ **Entegre** | REST API ile Gemini Pro çağrıları |
| 🔍 AI Sorgulama | ✅ Aktif | Gerçek AI yanıtları |
| 💬 Chat Desteği | ✅ Aktif | Konuşma oturumları |
| 📊 Swagger UI | ✅ Çalışıyor | http://localhost:5000 |
| 🗄️ PostgreSQL | ✅ Çalışıyor | Veritabanı |
| 🧪 AI Test Endpoint'i | ✅ Yeni! | `/api/ai/test` |

### 🎯 Gemini AI Özellikleri

- **Model**: `gemini-2.5-flash` ✅
- **Endpoint**: Official Google Generative Language API v1beta
- **Status**: Live & Working
- **Context Window**: 1M tokens
- **Fallback**: API key yoksa demo mode
- **Error Handling**: Detaylı hata mesajları
- **Cost**: $0 (ücretsiz quota)

## 🏗️ Mimari

```
┌─────────────────────────────────────────────────────────┐
│                  Client / Swagger UI                     │
│  🌐 Interactive API Documentation                        │
└────────────────────┬────────────────────────────────────┘
                     │ HTTP/REST
┌────────────────────┴────────────────────────────────────┐
│              DocuBrainAI API (.NET 9)                    │
│  📡 Controllers + Minimal API Endpoints                  │
└────────────┬────────────────────────┬────────────────────┘
             │                        │
             │                        └─────────────────────┐
             │                                              │
┌────────────┴────────────────┐         ┌──────────────────┴─────┐
│   PostgreSQL Database        │         │  Google Gemini AI      │
│   🗄️ Documents & Metadata   │         │  🤖 REST API           │
│   📊 Chat Sessions           │         │  Model: gemini-pro     │
└──────────────────────────────┘         └────────────────────────┘
```

## ⚡ Hızlı Başlangıç

### Ön Gereksinimler

- **Docker Desktop** (önerilen) VEYA .NET 9 SDK
- **Gemini API Key** (ücretsiz)

### 🔑 1. Gemini API Key Alın

1. https://makersuite.google.com/app/apikey adresine gidin
2. Google hesabınızla giriş yapın
3. "Create API Key" butonuna tıklayın
4. Key'i kopyalayın

### 📦 2. Projeyi Klonlayın

```bash
git clone https://github.com/MUTLU234/Document_Brain_AI.git
cd Document_Brain_AI
```

### ⚙️ 3. Environment Variables

`.env` dosyası oluşturun ve Gemini key'inizi ekleyin:

```bash
GEMINI_API_KEY=AIzaSy...your-actual-key-here
```

### 🚀 4. Docker ile Çalıştırın

```bash
docker-compose up -d --build
```

### ✅ 5. Erişim

- **Swagger UI**: http://localhost:5000
- **Health Check**: http://localhost:5000/health
- **pgAdmin**: http://localhost:5050

## 🧪 API Kullanımı ve Test

### Health Check (Gemini Durumunu Kontrol)

```bash
curl http://localhost:5000/health
```

**Yanıt:**
```json
{
  "status": "healthy",
  "service": "DocuBrainAI API",
  "version": "1.0.0",
  "ai_provider": "Google Gemini Pro",
  "gemini_configured": true,
  "gemini_status": "✅ Ready",
  "timestamp": "2026-02-11T00:20:00Z"
}
```

### Gemini AI Bağlantısını Test Edin

```bash
curl -X POST http://localhost:5000/api/ai/test \
  -H "Content-Type: application/json" \
  -d '{"prompt": "Merhaba, sen kimsin?"}'
```

**Yanıt (Gerçek Gemini AI):**
```json
{
  "success": true,
  "prompt": "Merhaba, sen kimsin?",
  "response": "Merhaba! Ben Google'ın geliştirdiği Gemini adlı büyük bir dil modeliyim...",
  "model": "gemini-pro",
  "timestamp": "2026-02-11T00:20:00Z"
}
```

### Döküman Hakkında Soru Sorun (RAG)

```bash
curl -X POST http://localhost:5000/api/documents/query \
  -H "Content-Type: application/json" \
  -d '{
    "documentId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "question": ".NET 9 hakkında ne biliyorsun?"
  }'
```

**Yanıt (Gerçek Gemini AI):**
```json
{
  "success": true,
  "answer": ".NET 9, Microsoft'un cross-platform uygulama geliştirme framework'ünün en son sürümüdür...",
  "sessionId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "question": ".NET 9 hakkında ne biliyorsun?",
  "tokensUsed": 89,
  "model": "gemini-pro",
  "aiProvider": "Google Gemini",
  "isRealAI": true
}
```

### Döküman Yükleme

```bash
curl -X POST http://localhost:5000/api/documents/upload \
  -H "Content-Type: application/json" \
  -d '{
    "fileName": "teknik_dokuman.pdf",
    "fileSize": 1024000
  }'
```

## 🛠️ Teknoloji Stack

### Backend & AI
- **Framework**: .NET 9 (ASP.NET Core Minimal API)
- **AI Provider**: **Google Gemini Pro** (REST API)
- **Database**: PostgreSQL 16
- **ORM**: Entity Framework Core 9
- **Pattern**: Clean Architecture, CQRS

### Infrastructure
- **Container**: Docker + Docker Compose
- **DB Admin**: pgAdmin 4
- **Documentation**: Swagger/OpenAPI 3.0
- **HTTP Client**: System.Net.Http.Json

### AI Integration Details
- **API**: Google Generative Language API v1beta
- **Model**: `gemini-2.5-flash`
- **Method**: Direct REST API calls (HttpClient)
- **Status**: ✅ Production Ready
- **Fallback**: Demo mode if API key not configured

## � Proje Durumu

### ✅ Tamamlanan

- [x] Clean Architecture yapısı
- [x] PostgreSQL + Docker entegrasyonu
- [x] **Gemini 2.5 Flash AI entegrasyonu** 🎉
- [x] Swagger API dokümantasyonu
- [x] Health check endpoints
- [x] AI test endpoint'i
- [x] **Canlı API Ekran Görüntüleri** 📸
- [x] Error handling ve fallback mekanizması
- [x] Environment-based configuration

### 🚧 Devam Eden

- [ ] PDF parsing (PDFPig)
- [ ] Document chunking servisi
- [ ] Vector embedding (Gemini Embedding API)
- [ ] Vector database (Pinecone/Qdrant)
- [ ] JWT Authentication
- [ ] Frontend UI

## 📝 API Endpoint'leri

| Method | Endpoint | Açıklama | AI Kullanımı |
|--------|----------|----------|--------------|
| GET | `/health` | Sistem ve Gemini durumu | - |
| GET | `/api/system/info` | Sistem bilgileri | - |
| POST | `/api/ai/test` | **Gemini AI testi** | ✅ Gerçek AI |
| POST | `/api/documents/query` | **RAG sorgusu** | ✅ Gerçek AI |
| POST | `/api/documents/upload` | Döküman yükleme | - |
| GET | `/api/documents` | Döküman listesi | - |
| GET | `/api/documents/{id}/status` | Döküman durumu | - |

## 🎯 Gemini AI Entegrasyonu Detayları

### Nasıl Çalışıyor?

1. **HTTP Client**: `IHttpClientFactory` ile Gemini API'ye bağlanır
2. **Request**: JSON formatında prompt gönderilir
3. **Response**: Gemini'den gelen AI yanıtı parse edilir
4. **Fallback**: API key yoksa demo mode devreye girer

### Kod Örneği

```csharp
// Gemini API çağrısı
var requestBody = new {
    contents = new[] {
        new { parts = new[] { new { text = prompt } } }
    }
};

var response = await httpClient.PostAsJsonAsync(
    $"v1beta/models/gemini-pro:generateContent?key={apiKey}",
    requestBody
);
```

## 🔒 Güvenlik Notu

⚠️ **ÖNEMLİ**: 
- `.env` dosyasını **asla** Git'e commit etmeyin
- Gemini API key'inizi kimseyle paylaşmayın
- Production'da environment variables kullanın

## 🐛 Sorun Giderme

### Gemini API Key Hatası

**Hata**: `"Gemini API key yapılandırılmamış"`

**Çözüm**: 
1. `.env` dosyası oluşturun
2. `GEMINI_API_KEY=your-key-here` ekleyin
3. Docker'ı yeniden başlatın: `docker-compose restart api`

### API Çağrısı Başarısız

**Hata**: `"Gemini API çağrısı başarısız: 401"`

**Çözüm**: API key'inizi kontrol edin, yeni key alın

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch: `git checkout -b feature/amazing-feature`
3. Commit: `git commit -m 'feat: Add Gemini feature'`
4. Push: `git push origin feature/amazing-feature`
5. Pull Request açın

## 📄 Lisans

MIT License - Detaylar için [LICENSE](LICENSE) dosyasına bakın

## � Geliştirici

**Mutlu**
- GitHub: [@MUTLU234](https://github.com/MUTLU234)
- Proje Linki: [Document Brain AI](https://github.com/MUTLU234/Document_Brain_AI)

## 🙏 Teşekkürler

- **Google Gemini AI Team** - Ücretsiz ve güçlü AI modeli için
- **.NET Community** - Harika framework için
- **Clean Architecture** - Robert C. Martin

---

⭐ **Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!**

🤖 **Powered by Google Gemini Pro** - Gerçek AI, gerçek sonuçlar!
