import { useEffect, useRef, useState } from "react";
import type { CSSProperties } from "react";

const SSE_URL = "https://localhost:5000/notifications/realtime";

export type NotificationRecord = {
  deviceId: string;
  customerName: string;
  message: string;
};

function useNotificationStream(url: string) {
  const [notifications, setNotifications] = useState<NotificationRecord[]>([]);
  const eventSourceRef = useRef<EventSource | null>(null);

  useEffect(() => {
    const eventSource = new EventSource(url);
    eventSourceRef.current = eventSource;

    eventSource.addEventListener("notifications", (event) => {
      const data: NotificationRecord = JSON.parse((event as MessageEvent).data);
      setNotifications((prev) => [data, ...prev]);
      console.log("SSE event", event);
    });

    eventSource.onerror = (error) => {
      console.error("SSE error", error);
      eventSource.close();
    };

    return () => {
      eventSource.close();
    };
  }, [url]);

  return notifications;
}

const styles: Record<string, CSSProperties> = {
  container: {
    padding: 24,
  },
  card: {
    marginBottom: 12,
    padding: 12,
    border: "1px solid #ddd",
    borderRadius: 6,
  },
};

function NotificationCard({
  notification,
}: {
  notification: NotificationRecord;
}) {
  return (
    <div style={styles.card}>
      <strong>{notification.customerName}</strong>
      <div>{notification.message}</div>
      <small>{notification.deviceId}</small>
    </div>
  );
}

export default function NotificationStreamPage() {
  const notifications = useNotificationStream(SSE_URL);

  return (
    <div style={styles.container}>
      <h2>📡 Live Notifications</h2>
      {notifications.map((notification, index) => (
        <NotificationCard key={index} notification={notification} />
      ))}
    </div>
  );
}
