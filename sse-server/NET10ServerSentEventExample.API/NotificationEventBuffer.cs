using System.Collections.Concurrent;
using System.Net.ServerSentEvents;

namespace NET10ServerSentEventExample.API;

/// <summary>
/// Server-Sent Events (SSE) için bildirim olaylarını yöneten thread-safe bir buffer sınıfı.
/// Bu sınıf, bildirimleri bir kuyrukta saklar ve istemcilerin bağlantı kopması durumunda
/// kaçırdıkları olayları "Last-Event-ID" mekanizması ile yeniden alabilmelerini sağlar.
/// Buffer boyutu aşıldığında en eski olaylar otomatik olarak silinir.
/// </summary>
public class NotificationEventBuffer(int maxBufferSize = 100)
{
    private readonly ConcurrentQueue<SseItem<NotificationRecord>> _buffer = new();
    private long _nextEventId = 1;

    public SseItem<NotificationRecord> Add(NotificationRecord notification)
    {
        var eventId = Interlocked.Increment(ref _nextEventId) - 1;
        var sseItem = new SseItem<NotificationRecord>(notification)
        {
            EventId = eventId.ToString()
        };

        _buffer.Enqueue(sseItem);

        // Maintain buffer size by removing the oldest items
        while (_buffer.Count > maxBufferSize)
        {
            _buffer.TryDequeue(out _);
        }

        return sseItem;
    }
    public IEnumerable<SseItem<NotificationRecord>> GetEventsAfter(string? lastEventId)
    {
        if (string.IsNullOrEmpty(lastEventId))
        {
            return [];
        }

        if (!long.TryParse(lastEventId, out var lastId))
        {
            return [];
        }

        return _buffer
            .Where(item => long.TryParse(item.EventId, out var itemId) && itemId > lastId)
            .OrderBy(item => long.Parse(item.EventId!));
    }
    public long GetCurrentEventId() => _nextEventId - 1;

}
