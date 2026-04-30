import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Button, List, Typography, Badge, message, Empty } from 'antd';
import { notificationsApi, type NotificationResponse } from '../../api/notifications';
import { ApiError } from '../../api/client';

export default function NotificationsPage() {
  const queryClient = useQueryClient();
  const [messageApi, contextHolder] = message.useMessage();

  const { data: notifications, isLoading, isError, error } = useQuery({
    queryKey: ['notifications'],
    queryFn: notificationsApi.getAll,
  });

  const markAsReadMutation = useMutation({
    mutationFn: (id: number) => notificationsApi.markAsRead(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['notifications'] });
      messageApi.success('Уведомление отмечено как прочитанное');
    },
    onError: (err) => {
      if (err instanceof ApiError) messageApi.error(err.message);
    },
  });

  return (
    <div style={{ padding: 24 }}>
      {contextHolder}
      <Typography.Title level={4}>Уведомления</Typography.Title>

      {isError && (
        <Typography.Text type="danger">
          {error instanceof ApiError ? error.message : 'Не удалось загрузить уведомления'}
        </Typography.Text>
      )}

      {!isLoading && notifications?.length === 0 && (
        <Empty description="У вас нет уведомлений" />
      )}

      <List
        loading={isLoading}
        dataSource={notifications}
        locale={{ emptyText: 'У вас нет уведомлений' }}
        renderItem={(notification: NotificationResponse) => (
          <List.Item
            actions={[
              !notification.isRead && (
                <Button
                  key="mark-read"
                  type="link"
                  onClick={() => markAsReadMutation.mutate(notification.id)}
                >
                  Отметить как прочитанное
                </Button>
              ),
            ].filter(Boolean)}
          >
            <List.Item.Meta
              title={
                <span>
                  {notification.title}{' '}
                  {!notification.isRead && <Badge status="processing" text="Новое" />}
                </span>
              }
              description={
                <div>
                  <Typography.Text>{notification.message}</Typography.Text>
                  <div style={{ marginTop: 8 }}>
                    <Typography.Text type="secondary">
                      {new Date(notification.createdAt).toLocaleString('ru-RU')}
                    </Typography.Text>
                  </div>
                </div>
              }
            />
          </List.Item>
        )}
      />
    </div>
  );
}
