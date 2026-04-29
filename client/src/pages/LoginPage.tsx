import { Button, Card, Alert, Form, Typography, Input } from 'antd';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth, type Role } from '../contexts/AuthContext';
import { ApiError } from "../api/client";
import { useState, useEffect } from 'react';

interface FormValues{
  email: string;
  password: string;
}

const ROLE_REDIRECTS: Record<Role, string> = {
  Customer: '/claims',
  Manager: '/queue/new',
  Admin: '/admin/users',
};

export default function LoginPage() {
  const { login, isAuthed, role } = useAuth();
  const navigate = useNavigate();
  const [errorMsg, setErrorMsg] = useState<string|null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (isAuthed && role) {
      navigate(ROLE_REDIRECTS[role], { replace: true });
    }
  }, [isAuthed, role, navigate]);

  const handleSubmit = async (values: FormValues) => {
    setErrorMsg(null);
    setLoading(true);
    try {
      await login(values.email, values.password);
    } catch (err) {
      if (err instanceof ApiError) {
        setErrorMsg(err.message);
      } else {
        setErrorMsg('Ошибка сети, попробуйте позже');
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div
      style={{
        display: 'flex',
        justifyContent: 'center',
        alignItems: 'center',
        minHeight: '100vh',
        background: '#f0f2f5',
      }}
    >
      <Card style={{ width: 400 }}>
        <Typography.Title level={3} style={{ textAlign: 'center', marginBottom: 4 }}>
          Автострахование
        </Typography.Title>
        <Typography.Text
          type="secondary"
          style={{ display: 'block', textAlign: 'center', marginBottom: 24 }}
        >
          Вход в аккаунт
        </Typography.Text>

        {errorMsg && (
          <Alert
            type="error"
            message={errorMsg}
            showIcon
            style={{ marginBottom: 16 }}
            closable
            onClose={() => setErrorMsg(null)}
          />
        )}

        <Form layout="vertical" onFinish={handleSubmit} autoComplete="off">
          <Form.Item
            label="Email"
            name="email"
            rules={[
              { required: true, message: 'Пожалуйста введите email' },
              { type: 'email', message: 'Введите корректный email' },
            ]}
          >
            <Input placeholder="you@example.com" autoComplete="email" />
          </Form.Item>

          <Form.Item
            label="Пароль"
            name="password"
            rules={[{ required: true, message: 'Пожалуйста введите пароль' }]}
          >
            <Input.Password placeholder="Пароль" autoComplete="current-password" />
          </Form.Item>

          <Form.Item style={{ marginBottom: 8 }}>
            <Button type="primary" htmlType="submit" block loading={loading}>
              Войти
            </Button>
          </Form.Item>
        </Form>

        <Typography.Text type="secondary" style={{ display: 'block', textAlign: 'center' }}>
          Нет аккаунта клиента?{' '}
          <Link to="/register">Зарегистрироваться</Link>
        </Typography.Text>
      </Card>
    </div>
  );
}
