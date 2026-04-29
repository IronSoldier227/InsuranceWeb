import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Button, Table, Tag, Typography, message, Modal, Input } from 'antd';
import type { TableColumnsType } from 'antd';
import { ApiError } from '../../api/client';
import { claimsApi, type ClaimResponse, type ClaimPriority } from '../../api/claims';
import PageEmpty from '../../components/PageEmpty';
import PageError from '../../components/PageError';
import PageLoading from '../../components/PageLoading';
import dayjs from 'dayjs';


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

export default function QueueAssignedPage() {
  const queryClient = useQueryClient();
  const [messageApi, contextHolder] = message.useMessage();
  const [rejectModalOpen, setRejectModalOpen] = useState(false);
  const [rejectId, setRejectId] = useState<number | null>(null);
  const [reason, setReason] = useState('');

  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['claims-queue-assigned'],
    queryFn: () => claimsApi.getAll({ assignedToMe: true, status: 'UnderReview' }),
  });

  const issueMutation = useMutation({
    mutationFn: (id: number) => claimsApi.changeStatus(id, { status: 'Approved' }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['claims-queue-assigned'] });
      queryClient.invalidateQueries({ queryKey: ['claims-queue-resolved'] });
      messageApi.success('Заявка подтверждена, клиенту доступна оплата');
    },
    onError: (err) => { if (err instanceof ApiError) messageApi.error(err.message); },
  });

  const rejectMutation = useMutation({
    mutationFn: ({ id, reason }: { id: number; reason: string }) => claimsApi.reject(id, { reason }),
    onSuccess: () => {
      setRejectModalOpen(false);
      setReason('');
      queryClient.invalidateQueries({ queryKey: ['claims-queue-assigned'] });
      messageApi.success('Заявка отклонена');
    },
    onError: (err) => { if (err instanceof ApiError) messageApi.error(err.message); },
  });

  const handleReject = (id: number) => {
    setRejectId(id);
    setRejectModalOpen(true);
  };

  const confirmReject = () => {
    if (rejectId) rejectMutation.mutate({ id: rejectId, reason: reason || 'Без причины' });
  };

  const columns: TableColumnsType<ClaimResponse> = [
    { title: 'Клиент', dataIndex: ['author', 'displayName'], key: 'author' },
    {
      title: 'Авто',
      key: 'vehicle',
      render: (_, r) => `${r.vehicleMake} ${r.vehicleModel} — ${r.vehiclePlate}`,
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
    {
      title: 'Действия',
      key: 'actions',
      width: 200,
      render: (_, r) => (
        <div style={{ display: 'flex', gap: 8 }}>
          <Button 
            type="primary" 
            size="small" 
            onClick={() => issueMutation.mutate(r.id)} 
            loading={issueMutation.isPending}
          >
            Подтвердить заявку
          </Button>
          <Button 
            danger 
            size="small" 
            onClick={() => handleReject(r.id)}
            disabled={rejectMutation.isPending}
          >
            Отклонить
          </Button>
        </div>
      ),
    },
  ];

  if (isLoading) return <PageLoading />;
  if (isError) return <PageError description={error instanceof ApiError ? error.message : 'Ошибка'} />;

  return (
    <>
      {contextHolder}
      <Typography.Title level={4}>Очередь: Мои заявки (В работе)</Typography.Title>
      {!data || data.length === 0 ? (
        <PageEmpty description="У вас нет заявок в работе" />
      ) : (
        <Table dataSource={data} columns={columns} rowKey="id" pagination={false} scroll={{ x: true }} />
      )}

      <Modal
        title="Отклонение заявки"
        open={rejectModalOpen}
        onOk={confirmReject}
        onCancel={() => setRejectModalOpen(false)}
        okText="Отклонить"
        okButtonProps={{ danger: true, loading: rejectMutation.isPending }}
        cancelText="Отмена"
      >
        <Input.TextArea
          placeholder="Укажите причину отклонения"
          value={reason}
          onChange={(e) => setReason(e.target.value)}
          rows={3}
          maxLength={500}
        />
      </Modal>
    </>
  );
}