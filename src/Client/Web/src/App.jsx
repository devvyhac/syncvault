import { AnimatePresence } from 'framer-motion';
import { Route, Routes, useLocation } from 'react-router-dom';
import { HomePage } from './routes/HomePage.jsx';
import { LoginPage } from './routes/LoginPage.jsx';
import { RegisterPage } from './routes/RegisterPage.jsx';
import { DashboardPage } from './routes/DashboardPage.jsx';
import { FolderManagementPage } from './routes/FolderManagementPage.jsx';
import { ActivityPage } from './routes/ActivityPage.jsx';
import { DeviceManagementPage } from './routes/DeviceManagementPage.jsx';
import { NotFoundPage } from './routes/NotFoundPage.jsx';
import { ProtectedRoute } from './components/ProtectedRoute.jsx';
import { TopNav } from './components/TopNav.jsx';

export default function App() {
  const location = useLocation();

  return (
    <div className="app-shell">
      <TopNav />
      <AnimatePresence mode="wait">
        <Routes location={location} key={location.pathname}>
          <Route path="/" element={<HomePage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route
            path="/dashboard"
            element={
              <ProtectedRoute>
                <DashboardPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/folders"
            element={
              <ProtectedRoute>
                <FolderManagementPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/activity"
            element={
              <ProtectedRoute>
                <ActivityPage />
              </ProtectedRoute>
            }
          />
          <Route
            path="/devices"
            element={
              <ProtectedRoute>
                <DeviceManagementPage />
              </ProtectedRoute>
            }
          />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </AnimatePresence>
    </div>
  );
}
