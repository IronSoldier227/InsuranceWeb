import { useMutation, useQuery } from '@tanstack/react-query';
import { useNavigate, useParams } from 'react-router-dom';
import { Button, Descriptions, Tag, Typography, Alert, message } from 'antd';
import { ArrowLeftOutlined } from '@ant-design/icons';
import { ApiError } from '../../api/client';
import { claimsApi, type ClaimStatus, type ClaimPriority } from '../../api/claims';
import PageError from '../../components/PageError';
import dayjs from 'dayjs';
import PageLoading from '../../components/PageLoading';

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

export default function ClaimDetailPage() {
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  const claimId = id ? parseInt(id, 10) : null;
  const [messageApi, contextHolder] = message.useMessage();

  const { data: claim, isLoading, isError, error, refetch } = useQuery({
    queryKey: ['claim', claimId],
    queryFn: () => claimsApi.getById(claimId!),
    enabled: claimId !== null && !isNaN(claimId),
  });

  const payMutation = useMutation({
    mutationFn: (id: number) => claimsApi.pay(id),
    onSuccess: () => {
      messageApi.success('Оплата прошла успешно, полис оформлен');
      refetch();
    },
    onError: (err) => {
      if (err instanceof ApiError) messageApi.error(err.message);
    },
  });

  if (isLoading) return <PageLoading/>;

  if (isError) {
    return (
      <PageError description={error instanceof ApiError ? error.message : 'Ошибка загрузки заявки'}/>
    );
  }

  if (!claim) {
    return (
      <Alert 
        message="Заявка не найдена" 
        description="Возможно, заявка была удалена или у вас нет прав на её просмотр." 
        type="warning" 
        showIcon 
        action={<Button type="primary" onClick={() => navigate('/claims')}>Вернуться к списку</Button>}
      />
    );
  }

  return (
    <div style={{ padding: 24 }}>
      {contextHolder}
      <Button icon={<ArrowLeftOutlined />} onClick={() => navigate('/claims')} style={{ marginBottom: 16 }}>
        Назад к списку
      </Button>

      <Typography.Title level={3} style={{ marginBottom: 24 }}>
        Заявка №{claim.id}
      </Typography.Title>

      <Descriptions column={1} bordered size="middle">
        <Descriptions.Item label="Тариф">{claim.tariffName}</Descriptions.Item>
        <Descriptions.Item label="Автомобиль">{`${claim.vehicleMake} ${claim.vehicleModel} — ${claim.vehiclePlate}`}</Descriptions.Item>
        <Descriptions.Item label="Статус">
          <Tag color={getStatusColor(claim.status)} style={{ fontSize: 14, padding: '4px 12px' }}>
            {getStatusLabel(claim.status)}
          </Tag>
        </Descriptions.Item>
        <Descriptions.Item label="Приоритет">
          <Tag color={getPriorityColor(claim.priority)} style={{ fontSize: 14, padding: '4px 12px' }}>
            {getPriorityLabel(claim.priority)}
          </Tag>
        </Descriptions.Item>
        {(claim.status === 'Approved' || claim.status === 'Issued') && (
          <Descriptions.Item label="Стоимость полиса">
            <Typography.Text strong>{claim.price.toLocaleString('ru-RU')} ₽</Typography.Text>
          </Descriptions.Item>
        )}
        <Descriptions.Item label="Дата создания">
          {dayjs(claim.createdAt).format('DD.MM.YYYY HH:mm')}
        </Descriptions.Item>
        <Descriptions.Item label="Автор">
          {claim.author.displayName} <Typography.Text type="secondary">({claim.author.email})</Typography.Text>
        </Descriptions.Item>
        {claim.assignee && (
          <Descriptions.Item label="Менеджер">
            {claim.assignee.displayName} <Typography.Text type="secondary">({claim.assignee.email})</Typography.Text>
          </Descriptions.Item>
        )}
      </Descriptions>

      {claim.status === 'UnderReview' && (
        <Alert
          message="Ваша заявка на рассмотрении"
          description="Менеджер работает над вашей заявкой. Вы получите уведомление, когда примут решение."
          type="info"
          showIcon
          style={{ marginTop: 24 }}
        />
      )}

      {claim.status === 'Rejected' && (
        <Alert
          message="Заявка отклонена"
          description="К сожалению, менеджер отклонил вашу заявку. Подробнее можно узнать в комментариях к заявке."
          type="error"
          showIcon
          style={{ marginTop: 24 }}
        />
      )}

      {claim.status === 'Approved' && (
        <div style={{ marginTop: 24 }}>
          <Alert
            message="Заявка подтверждена менеджером"
            description="Оплатите стоимость полиса, чтобы завершить оформление."
            type="info"
            showIcon
            style={{ marginBottom: 16 }}
          />
          <Button type="primary" onClick={() => payMutation.mutate(claim.id)} loading={payMutation.isPending}>
            Оплатить полис
          </Button>
        </div>
      )}

      {claim.status === 'Issued' && (
        <Alert
          message="Полис оформлен"
          description="Оплата получена, полис создан."
          type="success"
          showIcon
          style={{ marginTop: 24 }}
        />
      )}
    </div>
  );
}