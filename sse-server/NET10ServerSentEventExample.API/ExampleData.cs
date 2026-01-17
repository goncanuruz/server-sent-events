namespace NET10ServerSentEventExample.API;

public static class NotificationFactory
{
    private static readonly string[] CustomerNames =
    [
        "Ahmet Yılmaz",
        "Ayşe Demir",
        "Mehmet Kaya",
        "Elif Çelik",
        "Canan Arslan",
        "Mert Korkmaz"
    ];

    private static readonly string[] Messages =
    [
        "Yeni siparişiniz alındı",
        "Ödemeniz başarıyla tamamlandı",
        "Sürücü yola çıktı",
        "Randevunuz oluşturuldu",
        "Paketiniz teslim edildi",
        "İşleminiz iptal edildi"
    ];

    public static NotificationRecord CreateRandom()
    {
        var random = Random.Shared;

        return new NotificationRecord(
            DeviceId: Guid.NewGuid().ToString(),
            CustomerName: CustomerNames[random.Next(CustomerNames.Length)],
            Message: Messages[random.Next(Messages.Length)]
        );
    }
}
