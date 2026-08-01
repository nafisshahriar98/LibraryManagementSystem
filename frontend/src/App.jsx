import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import DashboardLayout from './components/DashboardLayout'
import DashboardPage from './pages/DashboardPage'
import LoginPage from './pages/LoginPage'
import BooksPage from './pages/BooksPage'
import BranchesPage from './pages/BranchesPage'
import MembersPage from './pages/MembersPage'
import BorrowReturnPage from './pages/BorrowReturnPage'
import ReservationsPage from './pages/ReservationsPage'
import ReportsPage from './pages/ReportsPage'
import ProtectedRoute from './auth/ProtectedRoute'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginPage />} />

        <Route element={<ProtectedRoute />}>
          <Route element={<DashboardLayout />}>
            <Route path="/dashboard" element={<DashboardPage />} />
            <Route path="/books" element={<BooksPage />} />
            <Route path="/branches" element={<BranchesPage />} />
            <Route path="/members" element={<MembersPage />} />
            <Route path="/borrow-return" element={<BorrowReturnPage />} />
            <Route path="/reservations" element={<ReservationsPage />} />
            <Route path="/reports" element={<ReportsPage />} />
          </Route>
        </Route>

        <Route
          path="/"
          element={<Navigate to="/login" replace />}
        />
      </Routes>
    </BrowserRouter>
  )
}

export default App
