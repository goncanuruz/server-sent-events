using System.Net.ServerSentEvents;
using System.Threading.Channels;
using Microsoft.AspNetCore.Mvc;

namespace NET10ServerSentEventExample.API;

public static class NotificationsStream
{
    public static void MapsNotificationsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("notifications/realtime", (ChannelReader<NotificationRecord> channelReader, CancellationToken cancellationToken) =>
        {
            return Results.ServerSentEvents(channelReader.ReadAllAsync(cancellationToken), "notifications");
        });

        app.MapGet("notifications/realtime/with-events", (
            ChannelReader<NotificationRecord> channelReader,
            NotificationEventBuffer eventBuffer,
            [FromHeader(Name = "Last-Event-ID")] string? lastEventId,
            CancellationToken cancellationToken
            ) =>
        {
            async IAsyncEnumerable<SseItem<NotificationRecord>> StreamEvents()
            {
                if (!string.IsNullOrWhiteSpace(lastEventId))
                {
                    var missedEvents = eventBuffer.GetEventsAfter(lastEventId);
                    foreach (var missedEvent in missedEvents)
                    {
                        yield return missedEvent;
                    }
                }

                await foreach (var order in channelReader.ReadAllAsync(cancellationToken))
                {
                    var sseItem = eventBuffer.Add(order);
                    yield return sseItem;
                }

            }
            return TypedResults.ServerSentEvents(StreamEvents(), "notifications");
        });

    }
}
