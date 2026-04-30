import { apiClient } from './client';

export interface PolicyResponse {
  id: number;
  policyNumber: string;
  claimId: number;
  tariffId: number;
  tariffName: string;
  vehicleId: number;
  vehicleMake: string;
  vehicleModel: string;
  vehiclePlate: string;
  price: number;
  isActive: boolean;
  issuedAt: string;
  validUntil: string;
}

export const policiesApi = {
  getAll: () => apiClient.get<PolicyResponse[]>('/api/policies'),
  getById: (id: number) => apiClient.get<PolicyResponse>(`/api/policies/${id}`),
};
