using System.Threading.Channels;

namespace NET10ServerSentEventExample.API;

/// <summary>
/// Arka planda çalışan ve periyodik olarak bildirim üreten servis sınıfı.
/// Bu servis, belirli aralıklarla (3-5 saniye) bildirim oluşturur ve
/// Channel aracılığıyla SSE endpoint'ine iletilmek üzere kuyruğa ekler.
/// Uygulama yaşam döngüsü boyunca sürekli çalışır ve graceful shutdown destekler.
/// </summary>
public class NotificationService(
    ChannelWriter<NotificationRecord> channelWriter,
    ILogger<NotificationService> logger
    ) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var random = new Random();
                logger.LogInformation($"[NotificationService] started.");

                NotificationRecord notification = NotificationFactory.CreateRandom();

                await channelWriter.WriteAsync(notification, stoppingToken);

                logger.LogInformation("[NotificationService] produced notification: {CustomerName}.",
                 notification.CustomerName);

                await Task.Delay(TimeSpan.FromSeconds(random.Next(3, 5)), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[NotificationService] ERROR");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }
}