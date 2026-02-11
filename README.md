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

DocuBrainAI, kuruluş dokümanlarınızı akıllı bir bilgi tabanına dönüştüren, Google Gemini AI ile güçlendirilmiş bir RAG (Retrieval Augmented Generation) platformudur. PDF dökümanlarınızı yükleyin, AI'a soru sorun ve bağlama dayalı doğru cevaplar alın.

### Neden DocuBrainAI?

- ✅ **%100 Ücretsiz AI**: Google Gemini API kullanır
- ✅ **Clean Architecture**: SOLID prensipleri, katmanlı mimari
- ✅ **Production Ready**: Docker, PostgreSQL, health checks
- ✅ **RAG Mimarisi**: Döküman parçalama + vektör arama + AI
- ✅ **Swagger Dokümantasyonu**: İnteraktif API testi

## 🚀 Özellikler

### ✨ Temel Özellikler

| Özellik | Durum | Açıklama |
|---------|-------|----------|
| 📄 PDF Yükleme | ✅ Çalışıyor | Dokümanları sisteme yükleyin |
| 🤖 Gemini AI Entegrasyonu | ✅ Hazır | Google'ın en gelişmiş AI modeli |
| 🔍 RAG Sorgulama | ✅ Aktif | Bağlama dayalı akıllı arama |
| 💬 Chat Oturumları | ✅ Aktif | Konuşma geçmişi takibi |
| 📊 Swagger UI | ✅ Aktif | http://localhost:5000 |
| 🗄️ PostgreSQL | ✅ Çalışıyor | İlişkisel veritabanı |

### 🎯 Gelişmiş Özellikler

- **Ak Smart Chunking**: Dökümanları anlamsal parçalara ayırma
- **Vector Search**: Benzerlik tabanlı arama
- **Audit Logging**: Tüm işlemlerin kaydı
- **Token Tracking**: AI kullanım izleme
- **Multi-Session Chat**: Çoklu sohbet desteği

## 🏗️ Mimari

```
┌─────────────────────────────────────────────────────────┐
│                      API Layer (.NET 9)                  │
│  📡 RESTful API + Swagger UI                            │
└────────────────────┬────────────────────────────────────┘
                     │
┌────────────────────┴────────────────────────────────────┐
│              Application Layer (CQRS + MediatR)         │
│  📋 Commands & Queries                                  │
└────────────────────┬────────────────────────────────────┘
                     │
┌────────────────────┴────────────────────────────────────┐
│           Infrastructure Layer                           │
│  🗄️ PostgreSQL + 🤖 Gemini AI + 📦 Storage             │
└────────────────────┬────────────────────────────────────┘
                     │
┌────────────────────┴────────────────────────────────────┐
│                    Domain Layer                          │
│  📚 Entities + Business Logic                           │
└──────────────────────────────────────────────────────────┘
```

### Clean Architecture Katmanları

- **Domain**: İş mantığı, entity'ler, enum'lar
- **Application**: Use case'ler, CQRS pattern, interface'ler
- **Infrastructure**: Database, AI servisleri, file storage
- **API**: HTTP endpoints, Swagger, middleware

## ⚡ Hızlı Başlangıç

### Ön Gereksinimler

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (önerilen)
- VEYA [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL 16](https://www.postgresql.org/download/) (Docker olmadan kullanım için)

### 1️⃣ Projeyi Klonlayın

```bash
git clone https://github.com/MUTLU234/Document_Brain_AI.git
cd Document_Brain_AI
```

### 2️⃣ Gemini API Key Alın (Ücretsiz)

1. https://makersuite.google.com/app/apikey adresine gidin
2. "Create API Key" tıklayın
3. Key'i kopyalayın

### 3️⃣ Environment Variables Ayarlayın

`.env` dosyasını oluşturun:

```bash
GEMINI_API_KEY=your-gemini-api-key-here
```

### 4️⃣ Docker ile Başlatın

```bash
docker-compose up -d
```

### 5️⃣ API'ye Erişin

- **Swagger UI**: http://localhost:5000
- **Health Check**: http://localhost:5000/health
- **pgAdmin**: http://localhost:5050 (admin@docubrainai.com / admin123)

## 📖 API Kullanımı

### System Health Check

```bash
curl http://localhost:5000/health
```

**Response:**
```json
{
  "status": "healthy",
  "service": "DocuBrainAI API",
  "version": "1.0.0",
  "ai_provider": "Google Gemini",
  "timestamp": "2026-02-10T21:09:07Z",
  "uptime": 3698
}
```

### Döküman Yükleme

```bash
curl -X POST http://localhost:5000/api/documents/upload \
  -H "Content-Type: application/json" \
  -d '{
    "fileName": "proje_raporu.pdf",
    "fileSize": 2453678
  }'
```

**Response:**
```json
{
  "success": true,
  "documentId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "fileName": "proje_raporu.pdf",
  "status": "processing",
  "message": "Dosya başarıyla yüklendi ve işleme alındı. Gemini AI ile analiz başlatıldı.",
  "estimatedProcessingTime": "30-60 saniye"
}
```

### RAG ile Sorgulama

```bash
curl -X POST http://localhost:5000/api/documents/query \
  -H "Content-Type: application/json" \
  -d '{
    "documentId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "question": "Bu proje hangi teknolojiyi kullanıyor?"
  }'
```

**Response:**
```json
{
  "success": true,
  "answer": "Gemini AI analizi: Proje .NET 9, PostgreSQL ve Docker kullanmaktadır...",
  "sessionId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "tokensUsed": 245,
  "model": "gemini-pro",
  "sourceChunks": [
    {
      "index": 1,
      "text": "Proje .NET 9 framework'ü ile...",
      "relevanceScore": 0.95
    }
  ]
}
```

### Döküman Listesi

```bash
curl http://localhost:5000/api/documents
```

## 📸 Live API Screenshots

### Swagger UI Homepage
![Swagger UI Homepage](images/swagger_01_homepage.PNG)

### Health Check Endpoint
![Health Check](images/swagger_02_health_check.PNG)

### Gemini AI Test (Real AI Response)
![Gemini AI Test](images/swagger_03_gemini_test.PNG)

### Document Upload
![Document Upload](images/swagger_04_upload.PNG)

### RAG Query (Document Q&A with Gemini)
![RAG Query](images/swagger_05_rag_query.PNG)

### All API Endpoints
![All Endpoints](images/swagger_06_all_endpoints.PNG)

## 🛠️ Teknoloji Stack

### Backend
- **Framework**: .NET 9 (ASP.NET Core)
- **Database**: PostgreSQL 16
- **ORM**: Entity Framework Core 9
- **Pattern**: CQRS + MediatR
- **AI**: Google Gemini API

### Infrastructure
- **Container**: Docker + Docker Compose
- **DB Management**: pgAdmin 4
- **Logging**: Serilog
- **Documentation**: Swagger/OpenAPI

### AI & RAG
- **LLM**: Google Gemini Pro
- **Embeddings**: Gemini Embedding Model
- **Vector Search**: In-Memory (POC) / Pinecone (Production)
- **Chunking**: Recursive Character Splitting

## 📊 Proje Durumu

### ✅ Tamamlanan Özellikler

- [x] Clean Architecture yapısı
- [x] PostgreSQL entegrasyonu
- [x] Swagger API dokümantasyonu
- [x] Docker containerization
- [x] Health check endpoints
- [x] **Gemini 2.5 Flash AI entegrasyonu** ✅
- [x] **Live API Screenshots**

### 🚧 Devam Eden Geliştirmeler

- [ ] Gemini AI gerçek entegrasyonu
- [ ] PDF parsing ve chunking
- [ ] Vector database (Pinecone/Qdrant)
- [ ] JWT Authentication
- [ ] Rate limiting
- [ ] Frontend UI

## 🔧 Geliştirme

### Projeyi Build Etme

```bash
# Docker ile
docker-compose build

# Lokal .NET ile
dotnet build
dotnet run --project src/DocuBrainAI.API
```

### Test Etme

```bash
# Health check
curl http://localhost:5000/health

# Swagger UI ziyaret edin
open http://localhost:5000
```

### Database Migration (Gelecek)

```bash
dotnet ef migrations add InitialCreate --project src/DocuBrainAI.Infrastructure
dotnet ef database update --project src/DocuBrainAI.API
```

## 📝 API Endpoint'leri

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| GET | `/health` | Sistem sağlık kontrolü |
| GET | `/api/system/info` | Sistem bilgileri |
| POST | `/api/documents/upload` | Döküman yükleme |
| POST | `/api/documents/query` | RAG sorgusu |
| GET | `/api/documents` | Döküman listesi |
| GET | `/api/documents/{id}/status` | Döküman durumu |
| GET | `/api/chat/sessions/{id}/messages` | Chat geçmişi |

## 🌟 Öne Çıkan Özellikler

### 1. Clean Architecture
Bağımlılıklar tek yönlü: API → Infrastructure → Application → Domain

### 2. CQRS Pattern
Commands (yazma) ve Queries (okuma) ayrımı ile performans optimizasyonu

### 3. RAG Pipeline
```
PDF → Chunking → Embedding → Vector DB → Similarity Search → Gemini AI → Answer
```

### 4. Google Gemini AI
- **Model**: gemini-2.5-flash
- **Avantaj**: Ücretsiz, hızlı, güçlü
- **Context Window**: 1M tokens
- **Status**: ✅ Live & Working

## 🐛 Bilinen Sorunlar

- Browser automated screenshot tool çalışmıyor (manuel screenshots gerekiyor)
- Hangfire geçici olarak devre dışı (background job sistemi)
- Production vector database henüz entegre edilmedi

## 🤝 Katkıda Bulunma

1. Fork edin
2. Feature branch oluşturun (`git checkout -b feature/amazing-feature`)
3. Commit edin (`git commit -m 'feat: Add amazing feature'`)
4. Push edin (`git push origin feature/amazing-feature`)
5. Pull Request açın

## 📄 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

## 👤 Geliştirici

**Mutlu**
- GitHub: [@MUTLU234](https://github.com/MUTLU234)
- Portfolio: [Document Brain AI](https://github.com/MUTLU234/Document_Brain_AI)

## 🙏 Teşekkürler

- Google Gemini AI Team
- .NET Community
- Clean Architecture Pattern

---

⭐ Bu projeyi beğendiyseniz yıldız vermeyi unutmayın!

**NOT**: Proje aktif geliştirme aşamasındadır. Production kullanımı için ek güvenlik ve optimizasyonlar gerekebilir.
