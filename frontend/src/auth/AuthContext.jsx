import { createContext, useContext, useMemo, useState } from 'react'
import { apiRequest } from '../api/apiClient'

const AuthContext = createContext(null)

function readStoredUser() {
  const value = localStorage.getItem('currentUser') ?? sessionStorage.getItem('currentUser')
  return value ? JSON.parse(value) : null
}

export function AuthProvider({ children }) {
  const [user, setUser] = useState(readStoredUser)

  async function login(email, password, rememberMe) {
    const response = await apiRequest('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    })

    const storage = rememberMe ? localStorage : sessionStorage
    const otherStorage = rememberMe ? sessionStorage : localStorage
    const currentUser = {
      id: response.userId,
      fullName: response.fullName,
      email: response.email,
      role: response.role,
    }

    otherStorage.removeItem('accessToken')
    otherStorage.removeItem('currentUser')
    storage.setItem('accessToken', response.accessToken)
    storage.setItem('currentUser', JSON.stringify(currentUser))
    setUser(currentUser)
  }

  function logout() {
    localStorage.removeItem('accessToken')
    localStorage.removeItem('currentUser')
    sessionStorage.removeItem('accessToken')
    sessionStorage.removeItem('currentUser')
    setUser(null)
  }

  const value = useMemo(() => ({ user, login, logout }), [user])
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

// The provider and its companion hook intentionally share this small module.
// eslint-disable-next-line react-refresh/only-export-components
export function useAuth() {
  return useContext(AuthContext)
}
