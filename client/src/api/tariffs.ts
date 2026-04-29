import { apiClient } from './client';

export interface TariffResponse {
  id: number;
  name: string;
  description: string;
  price: number;
  isActive: boolean;
}

export interface CreateTariffRequest {
  name: string;
  description: string;
  price: number;
}

export interface UpdateTariffRequest {
  name: string;
  description: string;
  price: number;
}

export interface SetActiveTariffRequest {
  isActive: boolean;
}

export const tariffApi = {
  getAll: (includeInactive = false) => 
    apiClient.get<TariffResponse[]>(`/api/tariffs?includeInactive=${includeInactive}`),
  
  create: (data: CreateTariffRequest) => 
    apiClient.post<TariffResponse>('/api/tariffs', data),
  
  update: (id: number, data: UpdateTariffRequest) => 
    apiClient.put<TariffResponse>(`/api/tariffs/${id}`, data),
  
  setActive: (id: number, data: SetActiveTariffRequest) => 
    apiClient.patch<TariffResponse>(`/api/tariffs/${id}/active`, data),
};