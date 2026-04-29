import { apiClient } from './client';

export interface VehicleResponse {
  id: number;
  make: string;
  model: string;
  year: number;
  plateNumber: string;
  vinNumber: string;
  enginePower: number;
  color: string;
}

export interface CreateVehicleRequest {
  make: string;
  model: string;
  year: number;
  plateNumber: string;
  vinNumber: string;
  enginePower: number;
  color: string;
}

export const vehiclesApi = {
  getAll: () => apiClient.get<VehicleResponse[]>('/api/vehicles'),
  create: (data: CreateVehicleRequest) => apiClient.post<VehicleResponse>('/api/vehicles', data),
};