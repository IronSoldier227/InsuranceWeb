import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Button, Form, Input, InputNumber, Modal, Table, message, Typography } from 'antd';
import type { TableColumnsType } from 'antd';
import { ApiError } from '../../api/client';
import { vehiclesApi, type VehicleResponse, type CreateVehicleRequest } from '../../api/vehicles';
import PageEmpty from '../../components/PageEmpty';
import PageError from '../../components/PageError';
import PageLoading from '../../components/PageLoading';

const vehiclesKey = ['vehicles'] as const;

export default function VehiclesPage() {
  const queryClient = useQueryClient();
  const [messageApi, contextHolder] = message.useMessage();
  const [modalOpen, setModalOpen] = useState(false);
  const [form] = Form.useForm<CreateVehicleRequest>();

  const { data, isLoading, isError, error } = useQuery({
    queryKey: vehiclesKey,
    queryFn: vehiclesApi.getAll,
  });

  const createMutation = useMutation({
    mutationFn: vehiclesApi.create,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: vehiclesKey });
      messageApi.success('Автомобиль добавлен');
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
      // validation errors handled by Ant Design
    }
  };

  const handleModalCancel = () => {
    if (createMutation.isPending) return;
    setModalOpen(false);
    form.resetFields();
  };

  const columns: TableColumnsType<VehicleResponse> = [
    { title: 'Марка', dataIndex: 'make', key: 'make' },
    { title: 'Модель', dataIndex: 'model', key: 'model' },
    { title: 'Год', dataIndex: 'year', key: 'year', width: 80 },
    { title: 'Госномер', dataIndex: 'plateNumber', key: 'plateNumber' },
    { title: 'VIN', dataIndex: 'vinNumber', key: 'vinNumber' },
    { title: 'Мощность (л.с.)', dataIndex: 'enginePower', key: 'enginePower', width: 140 },
    { title: 'Цвет', dataIndex: 'color', key: 'color' },
  ];

  if (isLoading) return <PageLoading />;
  if (isError) return <PageError description={error instanceof ApiError ? error.message : undefined} />;

  return (
    <>
      {contextHolder}
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
        <Typography.Title level={4} style={{ margin: 0 }}>Мои автомобили</Typography.Title>
        <Button type="primary" onClick={handleOpenCreate}>
          Добавить автомобиль
        </Button>
      </div>

      {!data || data.length === 0 ? (
        <PageEmpty description="У вас пока нет зарегистрированных автомобилей" />
      ) : (
        <Table<VehicleResponse>
          dataSource={data}
          columns={columns}
          rowKey="id"
          pagination={false}
          scroll={{ x: true }}
        />
      )}

      <Modal
        title="Добавление автомобиля"
        open={modalOpen}
        onOk={handleModalOk}
        onCancel={handleModalCancel}
        okButtonProps={{ loading: createMutation.isPending }}
        cancelButtonProps={{ disabled: createMutation.isPending }}
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="make" label="Марка" rules={[{ required: true, message: 'Введите марку' }, { max: 50 }]}>
            <Input maxLength={50} placeholder="Например: Toyota" />
          </Form.Item>
          <Form.Item name="model" label="Модель" rules={[{ required: true, message: 'Введите модель' }, { max: 50 }]}>
            <Input maxLength={50} placeholder="Например: Camry" />
          </Form.Item>
          <Form.Item name="year" label="Год выпуска" rules={[{ required: true, message: 'Введите год' }, { type: 'number', min: 1900, max: 2026 }]}>
            <InputNumber style={{ width: '100%' }} placeholder="2020" min={1900} max={2026} />
          </Form.Item>
          <Form.Item name="plateNumber" label="Госномер" rules={[{ required: true, message: 'Введите госномер' }, { max: 20 }]}>
            <Input maxLength={20} placeholder="А 000 АА 00" />
          </Form.Item>
          <Form.Item name="vinNumber" label="VIN-номер" rules={[{ required: true, message: 'Введите VIN' }, { max: 17, min: 17 }]}>
            <Input maxLength={17} placeholder="17 символов" />
          </Form.Item>
          <Form.Item name="enginePower" label="Мощность двигателя (л.с.)" rules={[{ required: true, message: 'Введите мощность' }, { type: 'number', min: 10, max: 1000 }]}>
            <InputNumber style={{ width: '100%' }} placeholder="150" min={10} max={1000} />
          </Form.Item>
          <Form.Item name="color" label="Цвет" rules={[{ required: true, message: 'Введите цвет' }, { max: 50 }]}>
            <Input maxLength={50} placeholder="Например: Черный" />
          </Form.Item>
        </Form>
      </Modal>
    </>
  );
}