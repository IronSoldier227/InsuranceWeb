import { Result, Button } from "antd";
import { useNavigate } from "react-router-dom";

export default function PageNotFound() {
    const navigate = useNavigate();
    return (
        <Result
            status="404"
            title="Страница не найдена"
            subTitle="Страница которую вы ищете не существует или была удалена."
            extra={
                <Button type="primary" onClick={() => navigate(-1)}>
                    Назад
                </Button>
            }
        />
    )
}