import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { Button, Form, Modal, Select, Table, Tag, Typography, message } from 'antd';
import type { TableColumnsType } from 'antd';
import { ApiError } from '../../api/client';
import { claimsApi, type ClaimResponse, type ClaimStatus, type ClaimPriority, type CreateClaimRequest } from '../../api/claims';
import { tariffApi } from '../../api/tariffs';
import { vehiclesApi } from '../../api/vehicles';
import PageEmpty from '../../components/PageEmpty';
import PageError from '../../components/PageError';
import PageLoading from '../../components/PageLoading';
import dayjs from 'dayjs';

const claimsKey = ['claims'] as const;
const tariffsKey = ['tariffs', { includeInactive: false }] as const;
const vehiclesKey = ['vehicles'] as const;

// Хелперы для отображения статусов и приоритетов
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

const getPriorityColor = (priority: ClaimPriority) => {
  switch (priority) {
    case 'Low': return 'default';
    case 'Medium': return 'orange';
    case 'High': return 'magenta';
    default: return 'default';
  }
};

const getStatusLabel = (status: ClaimStatus) => {
  switch (status) {
    case 'New': return 'Новая';
    case 'UnderReview': return 'На рассмотрении';
    case 'Approved': return 'Одобрена';
    case 'Rejected': return 'Отклонена';
    case 'Issued': return 'Оформлена';
    default: return status;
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

export default function ClaimsPage() {
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const [messageApi, contextHolder] = message.useMessage();
  const [modalOpen, setModalOpen] = useState(false);
  const [form] = Form.useForm<CreateClaimRequest>();

  const { data: claims, isLoading: claimsLoading, isError: claimsError, error: claimsErr } = useQuery({
    queryKey: claimsKey,
    queryFn: () => claimsApi.getAll(),
  });

  const { data: tariffs, isLoading: tariffsLoading } = useQuery({
    queryKey: tariffsKey,
    queryFn: () => tariffApi.getAll(false),
  });

  const { data: vehicles, isLoading: vehiclesLoading } = useQuery({
    queryKey: vehiclesKey,
    queryFn: vehiclesApi.getAll,
  });

  const createMutation = useMutation({
    mutationFn: claimsApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: claimsKey });
      messageApi.success('Заявка успешно создана');
      setModalOpen(false);
      form.resetFields();
    },
    onError: (err) => {
      if (err instanceof ApiError) messageApi.error(err.message);
    },
  });

  const handleOpenCreate = () => {
    form.resetFields();
    setModalOpen(true);
  };

  const handleModalOk = async () => {
    try {
      const values = await form.validateFields();
      createMutation.mutate(values);
    } catch {
    }
  };

  const handleModalCancel = () => {
    if (createMutation.isPending) return;
    setModalOpen(false);
    form.resetFields();
  };

  const columns: TableColumnsType<ClaimResponse> = [
    { title: 'Тариф', dataIndex: 'tariffName', key: 'tariffName' },
    {
      title: 'Автомобиль',
      key: 'vehicle',
      render: (_, record) => `${record.vehicleMake} ${record.vehicleModel} — ${record.vehiclePlate}`,
    },
    {
      title: 'Статус',
      dataIndex: 'status',
      key: 'status',
      width: 130,
      render: (status: ClaimStatus) => (
        <Tag color={getStatusColor(status)}>{getStatusLabel(status)}</Tag>
      ),
    },
    {
      title: 'Приоритет',
      dataIndex: 'priority',
      key: 'priority',
      width: 110,
      render: (priority: ClaimPriority) => (
        <Tag color={getPriorityColor(priority)}>{getPriorityLabel(priority)}</Tag>
      ),
    },
    {
      title: 'Дата создания',
      dataIndex: 'createdAt',
      key: 'createdAt',
      width: 150,
      render: (date: string) => dayjs(date).format('DD.MM.YYYY HH:mm'),
    },
  ];

  if (claimsLoading) return <PageLoading />;
  if (claimsError) return <PageError description={claimsErr instanceof ApiError ? claimsErr.message : 'Ошибка загрузки заявок'} />;

  return (
    <>
      {contextHolder}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
        <Typography.Title level={4} style={{ margin: 0 }}>Мои заявки</Typography.Title>
        <Button type="primary" onClick={handleOpenCreate}>Новая заявка</Button>
      </div>

      {!claims || claims.length === 0 ? (
        <PageEmpty description="У вас пока нет заявок" />
      ) : (
        <Table<ClaimResponse>
          dataSource={claims}
          columns={columns}
          rowKey="id"
          pagination={false}
          onRow={(record) => ({
            onClick: () => navigate(`/claims/${record.id}`),
            style: { cursor: 'pointer' },
          })}
        />
      )}

      <Modal
        title="Создание заявки"
        open={modalOpen}
        onOk={handleModalOk}
        onCancel={handleModalCancel}
        okButtonProps={{ loading: createMutation.isPending }}
        cancelButtonProps={{ disabled: createMutation.isPending }}
        destroyOnHidden
        width={500}
      >
        <Form form={form} layout="vertical">
          <Form.Item name="tariffId" label="Тип страховки (тариф)" rules={[{ required: true, message: 'Выберите тариф' }]}>
            <Select
              placeholder="Выберите тариф"
              loading={tariffsLoading}
              options={tariffs?.filter(t => t.isActive).map(t => ({ 
                label: `${t.name} — ${t.price.toLocaleString('ru-RU')} ₽`, 
                value: t.id 
              }))}
              showSearch
              optionFilterProp="label"
            />
          </Form.Item>

          <Form.Item name="vehicleId" label="Автомобиль" rules={[{ required: true, message: 'Выберите автомобиль' }]}>
            <Select
              placeholder="Выберите автомобиль"
              loading={vehiclesLoading}
              options={vehicles?.map(v => ({ 
                label: `${v.make} ${v.model} — ${v.plateNumber}`, 
                value: v.id 
              }))}
              showSearch
              optionFilterProp="label"
            />
          </Form.Item>

          <Form.Item name="priority" label="Приоритет" rules={[{ required: true, message: 'Выберите приоритет' }]}>
            <Select
              options={[
                { label: 'Низкий', value: 'Low' },
                { label: 'Средний', value: 'Medium' },
                { label: 'Высокий', value: 'High' },
              ]}
            />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
}