import { beforeEach, describe, expect, it, vi } from 'vitest';
import { apiClient } from './client';
import { usersApi } from './users';

vi.mock('./client', () => ({
  apiClient: {
    get: vi.fn(),
    put: vi.fn(),
  },
}));

const mockApiClient = vi.mocked(apiClient);

describe('usersApi', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('loads users for admin role management', async () => {
    mockApiClient.get.mockResolvedValueOnce([]);

    await usersApi.getAll();

    expect(mockApiClient.get).toHaveBeenCalledWith('/api/users');
  });

  it('updates user role through role endpoint', async () => {
    mockApiClient.put.mockResolvedValueOnce(undefined);

    await usersApi.updateRole('user-1', { role: 'Manager' });

    expect(mockApiClient.put).toHaveBeenCalledWith('/api/users/user-1/role', {
      role: 'Manager',
    });
  });
});
