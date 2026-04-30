import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import AppLayout from './components/AppLayout';
import { RequireAuth } from './components/RequireAuth';
import { RequireRole } from './components/RequireRole';
import ClaimDetailPage from './pages/customer/ClaimDetailPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import ClaimPage from './pages/customer/ClaimPage';
import PoliciesListPage from './pages/customer/PoliciesListPage';
import QueueNewPage from './pages/manager/QueueNewPage';
import QueueAssignedPage from './pages/manager/QueueAssignedPage';
import QueueResolvedPage from './pages/manager/QueueResolvedPage';
import NotificationsPage from './pages/customer/NotificationsPage';
import TariffsPage from './pages/admin/TariffsPage';
import UsersPage from './pages/admin/UsersPage';
import AuditLogsPage from './pages/admin/AuditLogsPage';
import PageNotFound from './components/PageNotFound';
import VehiclesPage from './pages/customer/VehiclesPage';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        
        <Route element={<RequireAuth><AppLayout /></RequireAuth>}>
          <Route path="/vehicles" element={<RequireRole roles ={["Customer"]}><VehiclesPage /></RequireRole>} />
          <Route path="/claims" element={<RequireRole roles={["Customer"]}><ClaimPage /></RequireRole>} />
          <Route path="/notifications" element={<RequireRole roles={["Customer"]}><NotificationsPage /></RequireRole>} />
          <Route path="/policies" element={<RequireRole roles={["Customer"]}><PoliciesListPage /></RequireRole>} />
          <Route path="/claims/:id" element={<RequireRole roles={["Customer"]}><ClaimDetailPage /></RequireRole>} />
          <Route path="/queue/new" element={<RequireRole roles={["Manager"]}><QueueNewPage /></RequireRole>} />
          <Route path="/queue/assigned" element={<RequireRole roles={["Manager"]}><QueueAssignedPage /></RequireRole>} />
          <Route path="/queue/resolved" element={<RequireRole roles={["Manager"]}><QueueResolvedPage /></RequireRole>} />
          <Route path="/admin/tariffs" element={<RequireRole roles={["Admin"]}><TariffsPage /></RequireRole>} />
          <Route path="/admin/users" element={<RequireRole roles={["Admin"]}><UsersPage /></RequireRole>} />
          <Route path="/admin/audit-logs" element={<RequireRole roles={["Admin"]}><AuditLogsPage /></RequireRole>} />
        </Route>

        <Route path="/" element={<Navigate to="/login" replace />} />
        <Route path="*" element={<PageNotFound />} />
      </Routes>
    </BrowserRouter>
  );
}