import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import './DashboardLayout.css'
import { useAuth } from '../auth/AuthContext'

function DashboardLayout() {
  const navigate = useNavigate()
  const { user, logout } = useAuth()

  function handleLogout() {
    logout()
    navigate('/login')
  }

  return (
    <div className="layout">
      <aside className="sidebar">
        <div className="sidebar-brand">
          <span className="sidebar-logo">LM</span>

          <div>
            <strong>Library</strong>
            <small>Management System</small>
          </div>
        </div>

        <nav className="sidebar-navigation">
          <NavLink
            to="/dashboard"
            className={({ isActive }) =>
              isActive ? 'navigation-link active' : 'navigation-link'
            }
          >
            Dashboard
          </NavLink>

          {user.role === 'Admin' && (
            <NavLink
              to="/branches"
              className={({ isActive }) =>
                isActive ? 'navigation-link active' : 'navigation-link'
              }
            >
              Branches
            </NavLink>
          )}
          <NavLink
            to="/books"
            className={({ isActive }) =>
              isActive ? 'navigation-link active' : 'navigation-link'
            }
          >
            Books
          </NavLink>
          <NavLink
            to="/members"
            className={({ isActive }) =>
              isActive ? 'navigation-link active' : 'navigation-link'
            }
          >
            Members
          </NavLink>
          <NavLink
            to="/borrow-return"
            className={({ isActive }) =>
              isActive ? 'navigation-link active' : 'navigation-link'
            }
          >
            Borrow & Return
          </NavLink>
          <NavLink
            to="/reservations"
            className={({ isActive }) =>
              isActive ? 'navigation-link active' : 'navigation-link'
            }
          >
            Reservations
          </NavLink>
          <NavLink
            to="/reports"
            className={({ isActive }) =>
              isActive ? 'navigation-link active' : 'navigation-link'
            }
          >
            Reports
          </NavLink>
        </nav>
      </aside>

      <div className="layout-main">
        <header className="topbar">
          <div>
            <strong>{user.fullName}</strong>
            <small>{user.email} · {user.role}</small>
          </div>

          <button type="button" onClick={handleLogout}>
            Logout
          </button>
        </header>

        <div className="page-content">
          <Outlet />
        </div>
      </div>
    </div>
  )
}

export default DashboardLayout
