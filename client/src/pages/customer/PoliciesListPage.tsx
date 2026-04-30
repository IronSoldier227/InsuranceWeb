import { useQuery } from '@tanstack/react-query';
import { Table, Tag, Typography } from 'antd';
import type { TableColumnsType } from 'antd';
import { ApiError } from '../../api/client';
import { policiesApi, type PolicyResponse } from '../../api/policies';
import PageEmpty from '../../components/PageEmpty';
import PageError from '../../components/PageError';
import PageLoading from '../../components/PageLoading';
import dayjs from 'dayjs';

export default function PoliciesListPage() {
  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['policies'],
    queryFn: () => policiesApi.getAll(),
  });

  const columns: TableColumnsType<PolicyResponse> = [
    { title: 'Номер полиса', dataIndex: 'policyNumber', key: 'policyNumber', width: 180 },
    { title: 'Тариф', dataIndex: 'tariffName', key: 'tariffName' },
    {
      title: 'Авто',
      key: 'vehicle',
      render: (_, record) => `${record.vehicleMake} ${record.vehicleModel} — ${record.vehiclePlate}`,
    },
    {
      title: 'Стоимость', dataIndex: 'price', key: 'price', width: 140,
      render: (price: number) => `${price.toLocaleString('ru-RU')} ₽`,
    },
    {
      title: 'Срок действия',
      dataIndex: 'validUntil',
      key: 'validUntil',
      width: 180,
      render: (value: string) => `до ${dayjs(value).format('DD.MM.YYYY')}`,
    },
    {
      title: 'Активен',
      dataIndex: 'isActive',
      key: 'isActive',
      width: 120,
      render: (active: boolean) => (
        <Tag color={active ? 'green' : 'red'}>
          {active ? 'Активен' : 'Неактивен'}
        </Tag>
      ),
    },
  ];

  if (isLoading) return <PageLoading />;
  if (isError) return <PageError description={error instanceof ApiError ? error.message : 'Ошибка загрузки полисов'} />;

  return (
    <>
      <Typography.Title level={4}>Мои полисы</Typography.Title>
      {!data || data.length === 0 ? (
        <PageEmpty description="У вас пока нет оформленных полисов" />
      ) : (
        <Table<PolicyResponse>
          dataSource={data}
          columns={columns}
          rowKey="id"
          pagination={false}
          scroll={{ x: true }}
        />
      )}
    </>
  );
}
