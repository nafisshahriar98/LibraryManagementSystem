const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5242/api'

export async function apiRequest(path, options = {}) {
  const token = localStorage.getItem('accessToken') ?? sessionStorage.getItem('accessToken')

  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  })

  if (response.status === 401) {
    localStorage.removeItem('accessToken')
    localStorage.removeItem('currentUser')
    sessionStorage.removeItem('accessToken')
    sessionStorage.removeItem('currentUser')
  }

  if (!response.ok) {
    const problem = await response.json().catch(() => null)
    throw new Error(problem?.detail ?? problem?.title ?? 'The request could not be completed.')
  }

  return response.status === 204 ? null : response.json()
}
