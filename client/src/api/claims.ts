import { apiClient } from './client';

export type ClaimStatus = 'New' | 'UnderReview' | 'Approved' | 'Rejected' | 'Issued';
export type ClaimPriority = 'Low' | 'Medium' | 'High';

export interface UserBrief {
  id: string;
  displayName: string;
  email: string;
}

export interface ClaimResponse {
  id: number;
  title: string;
  description: string;
  status: ClaimStatus;
  priority: ClaimPriority;
  createdAt: string;
  tariffId: number;
  tariffName: string;
  vehicleId: number;
  vehicleMake: string;
  vehicleModel: string;
  vehiclePlate: string;
  price: number;
  author: UserBrief;
  assignee: UserBrief | null;
}

export interface CreateClaimRequest {
  title: string;
  description: string;
  tariffId: number;
  vehicleId: number;
  priority: ClaimPriority;
}

export interface ChangeStatusRequest {
  status: ClaimStatus;
}

export interface RejectRequest {
  reason: string;
}

export const claimsApi = {
  getAll: (params?: { 
  unassignedOnly?: boolean; 
  assignedToMe?: boolean; 
  status?: string 
}) => {
  // Защита: если прилетел объект контекста TQ (свойство queryKey), игнорируем его
  const isQueryContext = params && 'queryKey' in params;
  const validParams = isQueryContext ? undefined : params;

  const searchParams = new URLSearchParams();
  if (validParams?.unassignedOnly) searchParams.append('unassignedOnly', 'true');
  if (validParams?.assignedToMe) searchParams.append('assignedToMe', 'true');
  if (validParams?.status) searchParams.append('status', validParams.status);

  const query = searchParams.toString();
  const url = `/api/claims${query ? '?' + query : ''}`;
  
  console.log(' claimsApi.getAll →', url); // 👈 Сразу увидишь итоговый URL
  return apiClient.get<ClaimResponse[]>(url);
},

  getById: (id: number) => apiClient.get<ClaimResponse>(`/api/claims/${id}`),
  create: (payload: CreateClaimRequest) => apiClient.post<ClaimResponse>('/api/claims', payload),
  assignToMe: (id: number) => apiClient.post<ClaimResponse>(`/api/claims/${id}/assign`),
  changeStatus: (id: number, payload: ChangeStatusRequest) => 
    apiClient.post<ClaimResponse>(`/api/claims/${id}/status`, payload),
  pay: (id: number) => apiClient.post<ClaimResponse>(`/api/claims/${id}/pay`),
  reject: (id: number, payload: RejectRequest) => 
    apiClient.post<ClaimResponse>(`/api/claims/${id}/reject`, payload),
};