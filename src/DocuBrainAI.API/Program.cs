using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("🚀 DocuBrainAI API Starting...");

// HTTP Client for Gemini API
builder.Services.AddHttpClient("GeminiAI", client =>
{
    client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "DocuBrainAI API - Gemini Powered", 
        Version = "1.0.0",
        Description = "RAG-based Document Intelligence Platform using Google Gemini AI"
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => 
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "DocuBrainAI API v1");
    c.RoutePrefix = string.Empty;
    c.DocumentTitle = "DocuBrainAI API - Gemini Powered";
});

app.UseCors("AllowAll");

// ===== HELPER FUNCTION =====
async Task<string> CallGeminiAI(HttpClient httpClient, string apiKey, string prompt)
{
    if (string.IsNullOrEmpty(apiKey) || apiKey == "your-gemini-api-key-here")
    {
        return "[DEMO MODE] Gemini API key yapılandırılmamış. Gerçek AI yanıtı için .env dosyasına GEMINI_API_KEY ekleyin. DEMO YANIT: " + prompt;
    }

    try
    {
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = prompt } }
                }
            }
        };

        var response = await httpClient.PostAsJsonAsync(
            $"v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}",
            requestBody
        );

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            return $"[HATA] Gemini API çağrısı başarısız: {response.StatusCode} - {error}";
        }

        var result = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var text = result?.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();

        return text ?? "[HATA] Gemini'den boş yanıt geldi";
    }
    catch (Exception ex)
    {
        return $"[HATA] Gemini AI çağrısı sırasında hata: {ex.Message}";
    }
}

// ===== ENDPOINTS =====

// Health Check
app.MapGet("/health", () =>
{
    var geminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
    var isConfigured = !string.IsNullOrEmpty(geminiKey) && geminiKey != "your-gemini-api-key-here";
    
    return Results.Ok(new
    {
        status = "healthy",
        service = "DocuBrainAI API",
        version = "1.0.0",
        ai_provider = "Google Gemini Pro",
        gemini_configured = isConfigured,
        gemini_status = isConfigured ? "✅ Ready" : "⚠️ API Key Required",
        timestamp = DateTime.UtcNow,
        uptime = Environment.TickCount64 / 1000
    });
})
.WithName("HealthCheck")
.WithTags("System");

// System Info
app.MapGet("/api/system/info", () =>
{
    var geminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
    var isConfigured = !string.IsNullOrEmpty(geminiKey) && geminiKey != "your-gemini-api-key-here";
    
    return Results.Ok(new
    {
        environment = app.Environment.EnvironmentName,
        dotnetVersion = Environment.Version.ToString(),
        osVersion = Environment.OSVersion.VersionString,
        processorCount = Environment.ProcessorCount,
        workingSet = Environment.WorkingSet / 1024 / 1024, // MB
        geminiConfigured = isConfigured,
        geminiApiEndpoint = "https://generativelanguage.googleapis.com/v1beta"
    });
})
.WithName("SystemInfo")
.WithTags("System");

// Document Upload (Mock)
app.MapPost("/api/documents/upload", ([FromBody] DocumentUploadRequest request) =>
{
    var documentId = Guid.NewGuid();
    return Results.Ok(new
    {
        success = true,
        documentId,
        fileName = request.FileName ?? "unknown.pdf",
        fileSize = request.FileSize ?? 0,
        status = "processing",
        message = "Dosya başarıyla yüklendi ve işleme alındı. Gemini AI ile analiz ediliyor.",
        estimatedProcessingTime = "30-60 saniye",
        timestamp = DateTime.UtcNow
    });
})
.WithName("UploadDocument")
.WithTags("Documents");

// Document Query (REAL GEMINI AI!)
app.MapPost("/api/documents/query", async (
    [FromBody] QueryRequest request,
    [FromServices] IHttpClientFactory httpClientFactory) =>
{
    var sessionId = Guid.NewGuid();
    var geminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
    var httpClient = httpClientFactory.CreateClient("GeminiAI");

    // Gerçek Gemini AI çağrısı
    var prompt = $@"Sen bir doküman analiz asistanısın. Kullanıcı sana bir döküman hakkında soru soruyor.

Kullanıcı Sorusu: {request.Question}

Lütfen profesyonel ve detaylı bir yanıt ver. Eğer döküman içeriği hakkında bilgin yoksa, genel bir cevap ver ve kullanıcıyı bilgilendir.";

    var aiAnswer = await CallGeminiAI(httpClient, geminiKey ?? "", prompt);

    return Results.Ok(new
    {
        success = true,
        answer = aiAnswer,
        sessionId,
        documentId = request.DocumentId,
        question = request.Question,
        tokensUsed = aiAnswer.Length / 4, // Rough estimation
        estimatedCost = 0.0,  // Gemini ücretsiz
        model = "gemini-2.5-flash",
        aiProvider = "Google Gemini",
        isRealAI = !aiAnswer.StartsWith("[DEMO MODE]") && !aiAnswer.StartsWith("[HATA]"),
        timestamp = DateTime.UtcNow
    });
})
.WithName("QueryDocument")
.WithTags("Documents")
.WithDescription("Gerçek Gemini AI ile döküman sorgulama");

// Test Gemini AI Connection
app.MapPost("/api/ai/test", async (
    [FromBody] TestAIRequest request,
    [FromServices] IHttpClientFactory httpClientFactory) =>
{
    var geminiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
    if (string.IsNullOrEmpty(geminiKey) || geminiKey == "your-gemini-api-key-here")
    {
        return Results.BadRequest(new
        {
            success = false,
            error = "Gemini API key yapılandırılmamış",
            message = "Lütfen .env dosyasına GEMINI_API_KEY ekleyin",
            howToGetKey = "https://makersuite.google.com/app/apikey"
        });
    }

    var httpClient = httpClientFactory.CreateClient("GeminiAI");
    var answer = await CallGeminiAI(httpClient, geminiKey, request.Prompt ?? "Merhaba, nasılsın?");

    return Results.Ok(new
    {
        success = !answer.StartsWith("[HATA]"),
        prompt = request.Prompt,
        response = answer,
        model = "gemini-2.5-flash",
        timestamp = DateTime.UtcNow
    });
})
.WithName("TestGeminiAI")
.WithTags("AI")
.WithDescription("Gemini AI bağlantısını test eder");

// Document Status
app.MapGet("/api/documents/{id}/status", (Guid id) =>
{
    return Results.Ok(new
    {
        documentId = id,
        fileName = "sample_document.pdf",
        fileSize = 2453678,
        status = "processed",
        isProcessed = true,
        chunkCount = 42,
        vectorCount = 42,
        uploadedAt = DateTime.UtcNow.AddMinutes(-15),
        processedAt = DateTime.UtcNow.AddMinutes(-10),
        processingDuration = "4.5 saniye",
        aiProvider = "Gemini Pro"
    });
})
.WithName("GetDocumentStatus")
.WithTags("Documents");

// List Documents (Mock)
app.MapGet("/api/documents", () =>
{
    return Results.Ok(new
    {
        total = 3,
        documents = new[]
        {
            new { id = Guid.NewGuid(), fileName = "proje_dokumani.pdf", status = "processed", uploadedAt = DateTime.UtcNow.AddHours(-2) },
            new { id = Guid.NewGuid(), fileName = "teknik_rapor.pdf", status = "processing", uploadedAt = DateTime.UtcNow.AddMinutes(-5) },
            new { id = Guid.NewGuid(), fileName = "kullanim_kilavuzu.pdf", status = "processed", uploadedAt = DateTime.UtcNow.AddDays(-1) }
        }
    });
})
.WithName("ListDocuments")
.WithTags("Documents");

Console.WriteLine("✅ DocuBrainAI API is running!");
Console.WriteLine("📖 Swagger UI: http://localhost:5000");
Console.WriteLine("❤️  Health Check: http://localhost:5000/health");
Console.WriteLine("🤖 AI Provider: Google Gemini Pro");

var geminiConfigured = !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("GEMINI_API_KEY"));
if (geminiConfigured)
{
    Console.WriteLine("✅ Gemini API Key: Configured");
}
else
{
    Console.WriteLine("⚠️  Gemini API Key: NOT CONFIGURED - Running in DEMO mode");
    Console.WriteLine("   Get your free key: https://makersuite.google.com/app/apikey");
}

app.Run();

// Request Models
record DocumentUploadRequest(string? FileName, long? FileSize);
record QueryRequest(Guid DocumentId, string Question, Guid? SessionId);
record TestAIRequest(string? Prompt);
