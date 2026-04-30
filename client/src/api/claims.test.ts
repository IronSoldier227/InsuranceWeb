import { beforeEach, describe, expect, it, vi } from 'vitest';
import { claimsApi, type CreateClaimRequest } from './claims';
import { apiClient } from './client';

vi.mock('./client', () => ({
  apiClient: {
    get: vi.fn(),
    post: vi.fn(),
  },
}));

const mockApiClient = vi.mocked(apiClient);

describe('claimsApi', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.spyOn(console, 'log').mockImplementation(() => undefined);
  });

  it('builds filtered claims URL from params', async () => {
    mockApiClient.get.mockResolvedValueOnce([]);

    await claimsApi.getAll({
      unassignedOnly: true,
      assignedToMe: true,
      status: 'Approved',
    });

    expect(mockApiClient.get).toHaveBeenCalledWith(
      '/api/claims?unassignedOnly=true&assignedToMe=true&status=Approved',
    );
  });

  it('ignores react-query context accidentally passed to getAll', async () => {
    mockApiClient.get.mockResolvedValueOnce([]);

    await claimsApi.getAll({ queryKey: ['claims'] } as unknown as Parameters<typeof claimsApi.getAll>[0]);

    expect(mockApiClient.get).toHaveBeenCalledWith('/api/claims');
  });

  it('posts create claim payload to claims endpoint', async () => {
    const payload: CreateClaimRequest = {
      title: 'Заявка',
      description: 'Описание',
      tariffId: 1,
      vehicleId: 2,
      priority: 'High',
    };
    mockApiClient.post.mockResolvedValueOnce({ id: 1 });

    await claimsApi.create(payload);

    expect(mockApiClient.post).toHaveBeenCalledWith('/api/claims', payload);
  });

  it('posts reject reason to claim reject endpoint', async () => {
    mockApiClient.post.mockResolvedValueOnce({ id: 7 });

    await claimsApi.reject(7, { reason: 'Недостаточно данных' });

    expect(mockApiClient.post).toHaveBeenCalledWith('/api/claims/7/reject', {
      reason: 'Недостаточно данных',
    });
  });

  it('posts assign, status change and payment actions to claim workflow endpoints', async () => {
    mockApiClient.post.mockResolvedValue({});

    await claimsApi.assignToMe(5);
    await claimsApi.changeStatus(5, { status: 'Approved' });
    await claimsApi.pay(5);

    expect(mockApiClient.post).toHaveBeenNthCalledWith(1, '/api/claims/5/assign');
    expect(mockApiClient.post).toHaveBeenNthCalledWith(2, '/api/claims/5/status', {
      status: 'Approved',
    });
    expect(mockApiClient.post).toHaveBeenNthCalledWith(3, '/api/claims/5/pay');
  });
});
