// =============================================================================
// .NET 10 Server-Sent Events (SSE) Örnek Uygulaması
// =============================================================================
// Bu uygulama, .NET 10'un yeni SSE desteğini kullanarak gerçek zamanlı bildirim
// sistemi oluşturmayı gösterir. Mimari şu bileşenlerden oluşur:
//
// 1. Channel<NotificationRecord>: Üretici-tüketici deseni için thread-safe kuyruk
// 2. NotificationService: Arka planda bildirim üreten BackgroundService
// 3. NotificationEventBuffer: Kaçırılan olayları yeniden gönderebilmek için buffer
// 4. SSE Endpoint: İstemcilere gerçek zamanlı bildirim akışı sağlar
// =============================================================================

using System.Threading.Channels;
using NET10ServerSentEventExample.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// CORS yapılandırması - localhost:5173'ten gelen isteklere izin ver
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

Channel<NotificationRecord> channel = Channel.CreateUnbounded<NotificationRecord>();
builder.Services.AddSingleton(channel);
builder.Services.AddSingleton(channel.Reader);
builder.Services.AddSingleton(channel.Writer);
// Register the event buffer
builder.Services.AddSingleton<NotificationEventBuffer>();
// Register the background worker
builder.Services.AddHostedService<NotificationService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();
// Map the SSE endpoints
app.MapsNotificationsEndpoints();

app.Run();
