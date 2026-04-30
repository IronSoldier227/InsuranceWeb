import { Layout, Menu, Button, Typography, Space, Badge } from "antd";
import { BellOutlined } from '@ant-design/icons';
import { useQuery } from '@tanstack/react-query';
import { Outlet, useLocation, useNavigate } from "react-router-dom";
import { useAuth } from "../contexts/AuthContext";
import { notificationsApi } from "../api/notifications";

const { Header, Sider, Content } = Layout;

const customerMenuItems = [
    { key: "/vehicles", label: "Мои авто" },
    { key: "/claims", label: "Мои заявки" },
    { key: "/policies", label: "Мои полисы" },
];

const managerMenuItems = [
    { key: "/queue/new", label: "Новые заявки" },
    { key: "/queue/assigned", label: "Заявки в обработке" },
    { key: "/queue/resolved", label: "Завершенные" },
];

const adminMenuItems = [
    { key: "/admin/users", label: "Пользователи" },
    { key: "/admin/tariffs", label: "Тарифы" },
    { key: "/admin/audit-logs", label: "Аудит" },
];

export default function AppLayout() {
    const { user, role, logout } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();

    const { data: notifications = [] } = useQuery({
        queryKey: ["notifications"],
        queryFn: notificationsApi.getAll,
        enabled: role === "Customer",
    });

    const unreadCount = notifications.filter(notification => !notification.isRead).length;

    const menuItems =
        role === "Customer"
            ? customerMenuItems
            : role === "Manager"
                ? managerMenuItems
                : role === "Admin"
                    ? adminMenuItems
                    : [];

    const handleLogout = () => {
        logout();
        navigate("/login");
    };

    const handleNotificationsClick = () => {
        navigate('/notifications');
    };

    return (
        <Layout style={{ minHeight: "100vh" }}>
            <Header
                style={{
                    display: "flex",
                    alignItems: "center",
                    justifyContent: "space-between",
                    padding: "0 24px",
                    background: "var(--accent)",
                }}
            >
                <Typography.Title level={4} style={{ color: "white", margin: 0 }}>
                    Автострахование
                </Typography.Title>
                <Space size="middle">
                    <Typography.Text style={{ color: "rgba(255,255,255,0.85)" }}>
                        {user?.displayName ?? "Гость"} · {role === "Customer" ? "Клиент" : role === "Manager" ? "Менеджер" : role === "Admin" ? "Администратор" : role}
                    </Typography.Text>
                    {role === "Customer" && (
                        <Badge count={unreadCount} size="small" offset={[0, 8]}>
                            <Button
                                aria-label="Открыть уведомления"
                                type="text"
                                icon={<BellOutlined style={{ color: 'white', fontSize: 18 }} />}
                                onClick={handleNotificationsClick}
                                style={{ color: 'white', padding: 0 }}
                            />
                        </Badge>
                    )}
                    <Button type="link" style={{ color: "white", padding: 0 }} onClick={handleLogout}>
                        Выйти
                    </Button>
                </Space>
            </Header>

            <Layout>
                <Sider width={220} style={{ background: "var(--bg)" }}>
                    <Menu
                        mode="inline"
                        selectedKeys={[location.pathname]}
                        style={{ height: "100%", borderRight: 0 }}
                        items={menuItems}
                        onClick={({ key }) => navigate(key)}
                        theme="light"
                    />
                </Sider>

                <Layout style={{ padding: "24px" }}>
                    <Content
                        style={{
                            background: "var(--bg)",
                            borderRadius: 8,
                            padding: 24,
                            minHeight: 360,
                        }}
                    >
                        <Outlet />
                    </Content>
                </Layout>
            </Layout>
        </Layout>
    );
}
