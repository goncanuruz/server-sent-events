# Server-Sent Events (SSE) Demo

.NET 10 ve React ile gerçek zamanlı bildirim sistemi örneği. Bu proje, Server-Sent Events (SSE) teknolojisini kullanarak sunucudan istemciye tek yönlü, gerçek zamanlı veri akışı sağlar.

## Proje Yapısı

```
ServerSentEvent/
├── sse-server/          # .NET 10 Backend API
└── sse-client/          # React Frontend (Vite + TypeScript)
```

## Özellikler

- **Gerçek zamanlı bildirimler**: SSE ile sunucudan istemciye anlık veri akışı
- **Last-Event-ID desteği**: Bağlantı kopması durumunda kaçırılan olayları yeniden alma
- **Thread-safe buffer**: Concurrent queue ile güvenli olay yönetimi
- **Channel pattern**: Producer-consumer deseni ile verimli mesaj kuyruğu

## Teknolojiler

### Backend (sse-server)
- .NET 10
- ASP.NET Core Minimal API
- `System.Net.ServerSentEvents` (Native SSE desteği)
- `System.Threading.Channels` (Producer-consumer pattern)
- OpenAPI/Swagger

### Frontend (sse-client)
- React 19
- TypeScript 5.9
- Vite 7
- EventSource API (Native SSE)

## Mimari

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐
│  Background     │────▶│     Channel      │────▶│   SSE Endpoint  │
│  Service        │     │  (Message Queue) │     │                 │
│  (Producer)     │     │                  │     │                 │
└─────────────────┘     └──────────────────┘     └────────┬────────┘
                                                          │
                        ┌──────────────────┐              │ SSE Stream
                        │   Event Buffer   │◀─────────────┤
                        │ (Last-Event-ID)  │              │
                        └──────────────────┘              ▼
                                                 ┌─────────────────┐
                                                 │  React Client   │
                                                 │  (EventSource)  │
                                                 └─────────────────┘
```

## Kurulum

### Backend

```bash
cd sse-server/NET10ServerSentEventExample.API
dotnet run
```

Sunucu `https://localhost:5000` adresinde çalışacaktır.

### Frontend

```bash
cd sse-client
npm install
npm run dev
```

İstemci `http://localhost:5173` adresinde çalışacaktır.

## API Endpoints

| Endpoint | Açıklama |
|----------|----------|
| `GET /notifications/realtime` | Temel SSE stream |
| `GET /notifications/realtime/with-events` | Last-Event-ID destekli SSE stream |
