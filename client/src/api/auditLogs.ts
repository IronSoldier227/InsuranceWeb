import { apiClient } from './client';

export interface AuditLogResponse {
  id: number;
  timestamp: string;
  actorDisplayName: string;
  actorRole: string;
  action: string;
  subject: string;
  entityId: number | null;
  details: string;
}

export const auditLogsApi = {
  getAll: () => apiClient.get<AuditLogResponse[]>('/api/audit-logs'),
};
