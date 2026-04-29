import { useQuery } from '@tanstack/react-query';
import { Table, Tag, Typography } from 'antd';
import type { TableColumnsType } from 'antd';
import { ApiError } from '../../api/client';
import { claimsApi, type ClaimResponse, type ClaimStatus, type ClaimPriority } from '../../api/claims';
import PageEmpty from '../../components/PageEmpty';
import PageError from '../../components/PageError';
import PageLoading from '../../components/PageLoading';
import dayjs from 'dayjs';

// 🔹 Те же хелперы
const getStatusColor = (status: ClaimStatus) => {
  switch (status) {
    case 'New': return 'blue';
    case 'UnderReview': return 'gold';
    case 'Approved': return 'green';
    case 'Rejected': return 'red';
    case 'Issued': return 'lime';
    default: return 'default';
  }
};

const getStatusLabel = (status: ClaimStatus) => {
  switch (status) {
    case 'New': return 'Новая';
    case 'UnderReview': return 'На рассмотрении';
    case 'Approved': return 'Одобрена';
    case 'Rejected': return 'Отклонена';
    case 'Issued': return 'Полис оформлен';
    default: return status;
  }
};

const getPriorityColor = (priority: ClaimPriority) => {
  switch (priority) {
    case 'Low': return 'default';
    case 'Medium': return 'orange';
    case 'High': return 'magenta';
    default: return 'default';
  }
};

const getPriorityLabel = (priority: ClaimPriority) => {
  switch (priority) {
    case 'Low': return 'Низкий';
    case 'Medium': return 'Средний';
    case 'High': return 'Высокий';
    default: return priority;
  }
};

export default function QueueResolvedPage() {
  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['claims-queue-resolved'],
    queryFn: () => claimsApi.getAll({ assignedToMe: true, status: 'Issued' }),
  });

  const columns: TableColumnsType<ClaimResponse> = [
    { title: 'Клиент', dataIndex: ['author', 'displayName'], key: 'author' },
    {
      title: 'Авто',
      key: 'vehicle',
      render: (_, r) => `${r.vehicleMake} ${r.vehicleModel} — ${r.vehiclePlate}`,
    },
    { title: 'Тариф', dataIndex: 'tariffName', key: 'tariffName' },
    {
      title: 'Статус',
      dataIndex: 'status',
      key: 'status',
      width: 130,
      render: (s: ClaimStatus) => (
        <Tag color={getStatusColor(s)}>{getStatusLabel(s)}</Tag>
      ),
    },
    {
      title: 'Приоритет',
      dataIndex: 'priority',
      key: 'priority',
      width: 110,
      render: (p: ClaimPriority) => (
        <Tag color={getPriorityColor(p)}>{getPriorityLabel(p)}</Tag>
      ),
    },
    {
      title: 'Дата',
      dataIndex: 'createdAt',
      key: 'createdAt',
      width: 150,
      render: (d: string) => dayjs(d).format('DD.MM.YYYY HH:mm'),
    },
  ];

  if (isLoading) return <PageLoading />;
  if (isError) return <PageError description={error instanceof ApiError ? error.message : 'Ошибка'} />;

  return (
    <>
      <Typography.Title level={4}>Очередь: Оформленные полисы</Typography.Title>
      {!data || data.length === 0 ? (
        <PageEmpty description="Нет оформленных полисов" />
      ) : (
        <Table dataSource={data} columns={columns} rowKey="id" pagination={false} scroll={{ x: true }} />
      )}
    </>
  );
}