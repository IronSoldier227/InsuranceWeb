import { apiClient } from './client';

export interface NotificationResponse {
  id: number;
  title: string;
  message: string;
  reference?: string | null;
  isRead: boolean;
  createdAt: string;
}

export const notificationsApi = {
  getAll: () => apiClient.get<NotificationResponse[]>('/api/notifications'),
  markAsRead: (id: number) => apiClient.patch<NotificationResponse>(`/api/notifications/${id}/read`),
};
