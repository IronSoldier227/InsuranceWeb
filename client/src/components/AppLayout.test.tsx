import { render, screen, waitFor } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { MemoryRouter } from 'react-router-dom';
import { vi } from 'vitest';
import AppLayout from './AppLayout';
import * as AuthContext from '../contexts/AuthContext';
import { notificationsApi } from '../api/notifications';

vi.mock('../contexts/AuthContext', () => ({
  useAuth: vi.fn(),
}));

vi.mock('../api/notifications', () => ({
  notificationsApi: {
    getAll: vi.fn(),
  },
}));

const mockUseAuth = vi.mocked(AuthContext.useAuth);
const mockNotificationsApi = vi.mocked(notificationsApi);

describe('AppLayout', () => {
  const queryClient = new QueryClient();

  beforeEach(() => {
    queryClient.clear();
    mockUseAuth.mockReturnValue({
      user: { id: 'user-1', email: 'test@example.com', displayName: 'Иван' },
      role: 'Customer',
      isAuthed: true,
      login: vi.fn(),
      register: vi.fn(),
      logout: vi.fn(),
      init: vi.fn(),
    });
  });

  afterEach(() => {
    vi.clearAllMocks();
  });

  it('renders customer header notification button and no sidebar notifications item', async () => {
    mockNotificationsApi.getAll.mockResolvedValueOnce([
      { id: 1, title: 'Тест', message: 'Уведомление', isRead: false, reference: '/claims/1', createdAt: new Date().toISOString() },
      { id: 2, title: 'Тест 2', message: 'Еще одно уведомление', isRead: false, reference: '/claims/2', createdAt: new Date().toISOString() },
    ]);

    render(
      <QueryClientProvider client={queryClient}>
        <MemoryRouter>
          <AppLayout />
        </MemoryRouter>
      </QueryClientProvider>
    );

    await waitFor(() => expect(mockNotificationsApi.getAll).toHaveBeenCalled());

    expect(screen.queryByText('Уведомления')).not.toBeInTheDocument();
    expect(screen.getByRole('button', { name: /открыть уведомления/i })).toBeInTheDocument();
    await waitFor(() => expect(screen.getByText('2')).toBeInTheDocument());
  });
});
