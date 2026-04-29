import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Button, Form, Input, InputNumber, Modal, Switch, Table, message, Typography } from 'antd';
import type { TableColumnsType } from 'antd';
import { ApiError, apiClient } from '../../api/client';
import PageEmpty from '../../components/PageEmpty';
import PageError from '../../components/PageError';
import PageLoading from '../../components/PageLoading';

interface Tariff {
  id: number;
  name: string;
  description: string;
  price: number;
  isActive: boolean;
}

const tariffsKey = ['tariffs', { includeInactive: true }] as const;

export default function TariffsPage() {
  const queryClient = useQueryClient();
  const [messageApi, contextHolder] = message.useMessage();

  const [modalOpen, setModalOpen] = useState(false);
  const [editTarget, setEditTarget] = useState<Tariff | null>(null);
  const [form] = Form.useForm<{ name: string; description: string; price: number }>();

  const { data, isLoading, isError, error } = useQuery({
    queryKey: tariffsKey,
    queryFn: () => apiClient.get<Tariff[]>('/api/tariffs?includeInactive=true'),
  });

  const createMutation = useMutation({
    mutationFn: (payload: { name: string; description: string; price: number }) => 
      apiClient.post<Tariff>('/api/tariffs', payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tariffsKey });
      messageApi.success('Тариф создан');
      setModalOpen(false);
      form.resetFields();
    },
    onError: (err) => {
      if (err instanceof ApiError) messageApi.error(err.message);
    },
  });

  const editMutation = useMutation({
    mutationFn: ({ id, name, description, price }: { id: number; name: string; description: string; price: number }) =>
      apiClient.put<Tariff>(`/api/tariffs/${id}`, { name, description, price }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tariffsKey });
      messageApi.success('Тариф обновлён');
      setModalOpen(false);
      form.resetFields();
    },
    onError: (err) => {
      if (err instanceof ApiError) messageApi.error(err.message);
    },
  });

  const toggleMutation = useMutation({
    mutationFn: ({ id, isActive }: { id: number; isActive: boolean }) =>
      apiClient.patch<Tariff>(`/api/tariffs/${id}/active`, { isActive }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tariffsKey });
    },
    onError: (err) => {
      if (err instanceof ApiError) messageApi.error(err.message);
    },
  });

  const anyMutationPending =
    createMutation.isPending || editMutation.isPending || toggleMutation.isPending;
  const modalMutationPending = createMutation.isPending || editMutation.isPending;

  const handleOpenCreate = () => {
    setEditTarget(null);
    form.resetFields();
    setModalOpen(true);
  };

  const handleOpenEdit = (tariff: Tariff) => {
    setEditTarget(tariff);
    form.setFieldsValue({ 
      name: tariff.name, 
      description: tariff.description,
      price: tariff.price 
    });
    setModalOpen(true);
  };

  const handleModalOk = async () => {
    try {
      const values = await form.validateFields();
      const name = values.name.trim();
      const description = values.description?.trim() || '';
      const price = values.price;
      if (editTarget) {
        editMutation.mutate({ id: editTarget.id, name, description, price });
      } else {
        createMutation.mutate({ name, description, price });
      }
    } catch {
      // form validation failed — Ant Design shows inline errors
    }
  };

  const handleModalCancel = () => {
    if (modalMutationPending) return;
    setModalOpen(false);
    form.resetFields();
  };

  const columns: TableColumnsType<Tariff> = [
    {
      title: 'Название',
      dataIndex: 'name',
      key: 'name',
      width: 200,
    },
    {
      title: 'Описание',
      dataIndex: 'description',
      key: 'description',
      render: (text: string) => (
        <Typography.Text style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-word' }}>
          {text || '—'}
        </Typography.Text>
      ),
    },
    {
      title: 'Цена',
      dataIndex: 'price',
      key: 'price',
      width: 120,
      render: (price: number) => `${price.toLocaleString('ru-RU')} ₽`,
    },
    {
      title: 'Активен',
      dataIndex: 'isActive',
      key: 'isActive',
      width: 120,
      render: (isActive: boolean, record) => (
        <Switch
          checked={isActive}
          disabled={anyMutationPending}
          onChange={(checked) => toggleMutation.mutate({ id: record.id, isActive: checked })}
        />
      ),
    },
    {
      title: 'Действия',
      key: 'actions',
      width: 100,
      render: (_, record) => (
        <Button onClick={() => handleOpenEdit(record)}>Изменить</Button>
      ),
    },
  ];

  if (isLoading) return <PageLoading />;
  if (isError)
    return <PageError description={(error instanceof ApiError ? error.message : undefined)} />;

  return (
    <>
      {contextHolder}
      <div style={{ marginBottom: 16 }}>
        <Button type="primary" onClick={handleOpenCreate}>
          Создать тариф
        </Button>
      </div>

      {!data || data.length === 0 ? (
        <PageEmpty description="Тарифы не найдены" />
      ) : (
        <Table<Tariff>
          dataSource={data}
          columns={columns}
          rowKey="id"
          pagination={false}
          scroll={{ x: true }}
        />
      )}

      <Modal
        title={editTarget ? 'Редактирование тарифа' : 'Создание тарифа'}
        open={modalOpen}
        onOk={handleModalOk}
        onCancel={handleModalCancel}
        okButtonProps={{ disabled: modalMutationPending, loading: modalMutationPending }}
        cancelButtonProps={{ disabled: modalMutationPending }}
        destroyOnHidden
        width={600}
      >
        <Form form={form} layout="vertical">
          <Form.Item
            name="name"
            label="Название тарифа"
            rules={[
              { required: true, message: 'Введите название' },
              { max: 100, message: 'Название не должно превышать 100 символов' },
            ]}
          >
            <Input maxLength={100} placeholder="Например: ОСАГО Базовый" />
          </Form.Item>
          <Form.Item
            name="description"
            label="Описание"
            rules={[{ max: 500, message: 'Описание не должно превышать 500 символов' }]}
          >
            <Input.TextArea rows={4} maxLength={500} placeholder="Описание тарифа" />
          </Form.Item>
          <Form.Item
            name="price"
            label="Цена (₽)"
            rules={[
              { required: true, message: 'Введите цену' },
              { type: 'number', min: 0.01, message: 'Цена должна быть больше 0' },
            ]}
          >
            <InputNumber 
              style={{ width: '100%' }} 
              placeholder="0.00" 
              min={0.01} 
              step={0.01} 
              precision={2}
              formatter={(value) => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ' ')}
            />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
}