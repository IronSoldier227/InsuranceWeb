import { apiClient } from './client';

export interface UserResponse {
  id: string;
  displayName: string;
  email: string;
  role: string;
}

export interface UpdateUserRoleRequest {
  role: string;
}

export const usersApi = {
  getAll: () => apiClient.get<UserResponse[]>('/api/users'),
  updateRole: (id: string, payload: UpdateUserRoleRequest) =>
    apiClient.put<void>(`/api/users/${id}/role`, payload),
};