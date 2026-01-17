namespace NET10ServerSentEventExample.API;

public record NotificationRecord(
    string DeviceId,
    string CustomerName,
    string Message
);