import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { apiClient, ApiError } from './client';

const oldFetch = global.fetch;

describe('apiClient', () => {
  beforeEach(() => {
    localStorage.clear();
    global.fetch = vi.fn();
  });

  afterEach(() => {
    vi.restoreAllMocks();
    global.fetch = oldFetch;
  });

  it('adds Authorization header when token is present', async () => {
    localStorage.setItem('token', 'test-token');
    (global.fetch as any).mockResolvedValueOnce({
      ok: true,
      status: 200,
      json: async () => ({ success: true }),
    });

    const result = await apiClient.get('/test');

    expect(result).toEqual({ success: true });
    expect(global.fetch).toHaveBeenCalledWith('http://localhost:5051/test', expect.objectContaining({
      headers: expect.objectContaining({
        Authorization: 'Bearer test-token',
      }),
    }));
  });

  it('throws ApiError with problem detail when response is not ok', async () => {
    (global.fetch as any).mockResolvedValueOnce({
      ok: false,
      status: 400,
      json: async () => ({ title: 'Bad Request', detail: 'Invalid input' }),
    });

    await expect(apiClient.get('/test')).rejects.toMatchObject({
      status: 400,
      message: 'Invalid input',
    });
  });

  it('serializes post body as json', async () => {
    (global.fetch as any).mockResolvedValueOnce({
      ok: true,
      status: 200,
      json: async () => ({ id: 1 }),
    });

    await apiClient.post('/api/test', { role: 'Manager' });

    expect(global.fetch).toHaveBeenCalledWith('http://localhost:5051/api/test', expect.objectContaining({
      method: 'POST',
      body: JSON.stringify({ role: 'Manager' }),
      headers: expect.objectContaining({
        'Content-Type': 'application/json',
      }),
    }));
  });

  it('returns undefined for no-content responses', async () => {
    (global.fetch as any).mockResolvedValueOnce({
      ok: true,
      status: 204,
      json: vi.fn(),
    });

    await expect(apiClient.delete('/api/test/1')).resolves.toBeUndefined();
  });
});
