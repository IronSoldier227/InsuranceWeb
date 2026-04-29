import { type ReactNode } from "react";
import { useAuth, type Role } from "../contexts/AuthContext";
import ForbiddenPage from "../components/ForbiddenPage";
import PageLoading from "./PageLoading";

interface Props {
    roles: Role[];
    children: ReactNode;
}

export function RequireRole({ roles, children }: Props) {
    const { role, isAuthed } = useAuth();
    if (!isAuthed) return <PageLoading />;
    if (!role || !roles.includes(role)) return <ForbiddenPage />;
    return <>{children}</>;
}