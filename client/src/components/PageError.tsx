import { Alert } from "antd";

interface Props {
    description?: string;
}

export default function PageError({ description = "Что-то пошло не так. Попробуйте снова" }: Props) {
    return (
        <div style={{ padding: 48 }}>
            <Alert type="error" description={description} showIcon />
        </div>
    )
}