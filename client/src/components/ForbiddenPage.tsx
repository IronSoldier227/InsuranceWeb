import { Result, Button } from "antd";
import { useNavigate } from "react-router-dom";

export default function ForbiddenPage() {
  const navigate = useNavigate();
  return (
    <Result
      status="403"
      title="Доступ запрещен"
      subTitle="У вас нет разрешения на просмотр данной страницы"
      extra={
        <Button type="primary" onClick={() => navigate(-1)}>
          Назад
        </Button>
      }
    />
  );
}
