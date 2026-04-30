import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { vi } from 'vitest';
import NotificationsPage from './NotificationsPage';
import { notificationsApi } from '../../api/notifications';

vi.mock('../../api/notifications', () => ({
  notificationsApi: {
    getAll: vi.fn(),
    markAsRead: vi.fn(),
  },
}));

const mockNotificationsApi = vi.mocked(notificationsApi);

describe('NotificationsPage', () => {
  const queryClient = new QueryClient();

  beforeEach(() => {
    queryClient.clear();
  });

  afterEach(() => {
    vi.clearAllMocks();
  });

  it('renders notification list and marks item as read', async () => {
    mockNotificationsApi.getAll.mockResolvedValueOnce([
      { id: 1, title: 'Уведомление 1', message: 'Текст', reference: '/claims/1', isRead: false, createdAt: new Date().toISOString() },
    ]);
    mockNotificationsApi.markAsRead.mockResolvedValueOnce({
      id: 1,
      title: 'Уведомление 1',
      message: 'Текст',
      reference: '/claims/1',
      isRead: true,
      createdAt: new Date().toISOString(),
    });

    render(
      <QueryClientProvider client={queryClient}>
        <NotificationsPage />
      </QueryClientProvider>
    );

    await waitFor(() => expect(mockNotificationsApi.getAll).toHaveBeenCalled());
    expect(await screen.findByText('Уведомление 1')).toBeInTheDocument();
    expect(await screen.findByRole('button', { name: /отметить как прочитанное/i })).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: /отметить как прочитанное/i }));
    await waitFor(() => expect(mockNotificationsApi.markAsRead).toHaveBeenCalledWith(1));
  });
});
