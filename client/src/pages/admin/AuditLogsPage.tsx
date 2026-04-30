import { useQuery } from '@tanstack/react-query';
import { Table, Typography } from 'antd';
import type { TableColumnsType } from 'antd';
import { ApiError } from '../../api/client';
import { auditLogsApi, type AuditLogResponse } from '../../api/auditLogs';
import PageEmpty from '../../components/PageEmpty';
import PageError from '../../components/PageError';
import PageLoading from '../../components/PageLoading';
import dayjs from 'dayjs';

export default function AuditLogsPage() {
  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['audit-logs'],
    queryFn: () => auditLogsApi.getAll(),
  });

  const columns: TableColumnsType<AuditLogResponse> = [
    {
      title: 'Время',
      dataIndex: 'timestamp',
      key: 'timestamp',
      width: 200,
      render: (timestamp: string) => dayjs(timestamp).format('DD.MM.YYYY HH:mm:ss'),
    },
    { title: 'Пользователь', dataIndex: 'actorDisplayName', key: 'actorDisplayName', width: 240 },
    { title: 'Роль', dataIndex: 'actorRole', key: 'actorRole', width: 120 },
    { title: 'Действие', dataIndex: 'action', key: 'action', width: 220 },
    { title: 'Субъект', dataIndex: 'subject', key: 'subject', width: 140 },
    { title: 'Детали', dataIndex: 'details', key: 'details' },
  ];

  if (isLoading) return <PageLoading />;
  if (isError) return <PageError description={error instanceof ApiError ? error.message : 'Ошибка загрузки аудита'} />;

  return (
    <>
      <Typography.Title level={4}>Аудит действий</Typography.Title>
      {!data || data.length === 0 ? (
        <PageEmpty description="Аудит пока пуст" />
      ) : (
        <Table<AuditLogResponse> dataSource={data} columns={columns} rowKey="id" pagination={false} scroll={{ x: true }} />
      )}
    </>
  );
}
