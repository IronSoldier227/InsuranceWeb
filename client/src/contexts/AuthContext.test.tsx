import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { AuthProvider, useAuth } from './AuthContext';
import { apiClient } from '../api/client';

vi.mock('../api/client', () => ({
  ApiError: class ApiError extends Error {
    status: number;

    constructor(status: number, message: string) {
      super(message);
      this.status = status;
    }
  },
  apiClient: {
    get: vi.fn(),
    post: vi.fn(),
  },
}));

const mockApiClient = vi.mocked(apiClient);

function AuthProbe() {
  const auth = useAuth();

  return (
    <div>
      <span>{auth.user ? `${auth.user.displayName}:${auth.role}` : 'guest'}</span>
      <button onClick={() => auth.login('login@test.ru', 'Pass123')}>login</button>
      <button onClick={() => auth.register('Иван', 'ivan@test.ru', 'Pass123')}>register</button>
      <button onClick={auth.logout}>logout</button>
    </div>
  );
}

function renderAuthProvider() {
  return render(
    <AuthProvider>
      <AuthProbe />
    </AuthProvider>,
  );
}

describe('AuthContext', () => {
  beforeEach(() => {
    localStorage.clear();
    document.documentElement.removeAttribute('data-theme');
    vi.clearAllMocks();
  });

  it('initializes current user from stored token', async () => {
    localStorage.setItem('token', 'stored-token');
    mockApiClient.get.mockResolvedValueOnce({
      id: 'manager-1',
      email: 'manager@test.ru',
      displayName: 'Менеджер',
      role: 'Manager',
    });

    renderAuthProvider();

    expect(await screen.findByText('Менеджер:Manager')).toBeInTheDocument();
    expect(mockApiClient.get).toHaveBeenCalledWith('/api/auth/me');
    expect(document.documentElement).toHaveAttribute('data-theme', 'Manager');
  });

  it('login stores token and refreshes current user', async () => {
    mockApiClient.post.mockResolvedValueOnce({ accessToken: 'login-token' });
    mockApiClient.get.mockResolvedValueOnce({
      id: 'customer-1',
      email: 'customer@test.ru',
      displayName: 'Клиент',
      role: 'Customer',
    });

    renderAuthProvider();
    await screen.findByText('guest');

    await userEvent.click(screen.getByRole('button', { name: 'login' }));

    expect(await screen.findByText('Клиент:Customer')).toBeInTheDocument();
    expect(localStorage.getItem('token')).toBe('login-token');
    expect(mockApiClient.post).toHaveBeenCalledWith('/api/auth/login', {
      email: 'login@test.ru',
      password: 'Pass123',
    });
  });

  it('register stores token and sends display name with credentials', async () => {
    mockApiClient.post.mockResolvedValueOnce({ accessToken: 'register-token' });
    mockApiClient.get.mockResolvedValueOnce({
      id: 'customer-2',
      email: 'ivan@test.ru',
      displayName: 'Иван',
      role: 'Customer',
    });

    renderAuthProvider();
    await screen.findByText('guest');

    await userEvent.click(screen.getByRole('button', { name: 'register' }));

    expect(await screen.findByText('Иван:Customer')).toBeInTheDocument();
    expect(localStorage.getItem('token')).toBe('register-token');
    expect(mockApiClient.post).toHaveBeenCalledWith('/api/auth/register', {
      displayName: 'Иван',
      email: 'ivan@test.ru',
      password: 'Pass123',
    });
  });

  it('logout clears auth state and role theme', async () => {
    localStorage.setItem('token', 'stored-token');
    mockApiClient.get.mockResolvedValueOnce({
      id: 'admin-1',
      email: 'admin@test.ru',
      displayName: 'Админ',
      role: 'Admin',
    });

    renderAuthProvider();
    await screen.findByText('Админ:Admin');

    await userEvent.click(screen.getByRole('button', { name: 'logout' }));

    await waitFor(() => expect(screen.getByText('guest')).toBeInTheDocument());
    expect(localStorage.getItem('token')).toBeNull();
    expect(document.documentElement).not.toHaveAttribute('data-theme');
  });
});
