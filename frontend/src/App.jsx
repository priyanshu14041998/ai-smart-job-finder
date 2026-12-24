import { Navigate, Route, Routes } from 'react-router-dom'
import { GuestRoute, ProtectedRoute } from './components/RouteGuards.jsx'
import AppLayout from './layouts/AppLayout.jsx'
import AuthLayout from './layouts/AuthLayout.jsx'
import AdminCompaniesPage from './pages/admin/AdminCompaniesPage.jsx'
import AdminDashboardPage from './pages/admin/AdminDashboardPage.jsx'
import AdminJobsPage from './pages/admin/AdminJobsPage.jsx'
import AdminResumesPage from './pages/admin/AdminResumesPage.jsx'
import AdminSourcesPage from './pages/admin/AdminSourcesPage.jsx'
import AdminUsersPage from './pages/admin/AdminUsersPage.jsx'
import AssistantPage from './pages/AssistantPage.jsx'
import CompaniesPage from './pages/CompaniesPage.jsx'
import DashboardPage from './pages/DashboardPage.jsx'
import JobDetailPage from './pages/JobDetailPage.jsx'
import JobsPage from './pages/JobsPage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import NotFoundPage from './pages/NotFoundPage.jsx'
import PreferencesPage from './pages/PreferencesPage.jsx'
import RegisterPage from './pages/RegisterPage.jsx'
import ResumeDetailPage from './pages/ResumeDetailPage.jsx'
import ResumesPage from './pages/ResumesPage.jsx'
import TailoredDetailPage from './pages/TailoredDetailPage.jsx'
import TailoredPage from './pages/TailoredPage.jsx'
import TrackerPage from './pages/TrackerPage.jsx'
import { ROLES } from './utils/roles.js'

export default function App() {
  return (
    <Routes>
      <Route element={<GuestRoute />}>
        <Route element={<AuthLayout />}>
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
        </Route>
      </Route>

      <Route element={<ProtectedRoute role={ROLES.user} />}>
        <Route element={<AppLayout />}>
          <Route path="/dashboard" element={<DashboardPage />} />
          <Route path="/resumes" element={<ResumesPage />} />
          <Route path="/resumes/:id" element={<ResumeDetailPage />} />
          <Route path="/jobs" element={<JobsPage />} />
          <Route path="/jobs/:id" element={<JobDetailPage />} />
          <Route path="/companies" element={<CompaniesPage />} />
          <Route path="/tracker" element={<TrackerPage />} />
          <Route path="/tailored" element={<TailoredPage />} />
          <Route path="/tailored/:id" element={<TailoredDetailPage />} />
          <Route path="/assistant" element={<AssistantPage />} />
          <Route path="/preferences" element={<PreferencesPage />} />
        </Route>
      </Route>

      <Route element={<ProtectedRoute role={ROLES.admin} />}>
        <Route element={<AppLayout />}>
          <Route path="/admin" element={<AdminDashboardPage />} />
          <Route path="/admin/users" element={<AdminUsersPage />} />
          <Route path="/admin/resumes" element={<AdminResumesPage />} />
          <Route path="/admin/companies" element={<AdminCompaniesPage />} />
          <Route path="/admin/jobs" element={<AdminJobsPage />} />
          <Route path="/admin/sources" element={<AdminSourcesPage />} />
        </Route>
      </Route>

      <Route path="/" element={<Navigate to="/login" replace />} />
      <Route path="*" element={<NotFoundPage />} />
    </Routes>
  )
}
