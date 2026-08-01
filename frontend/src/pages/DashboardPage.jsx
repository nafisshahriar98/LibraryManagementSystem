import { useEffect, useState } from 'react'
import { apiRequest } from '../api/apiClient'
import './DashboardPage.css'

function DashboardPage() {
  const [summary, setSummary] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    apiRequest('/dashboard').then(setSummary).catch((requestError) => setError(requestError.message))
  }, [])

  if (error) return <p role="alert">{error}</p>
  if (!summary) return <p>Loading dashboard...</p>

  const cards = [
    ['Book Titles', summary.totalBooks],
    ['Available Copies', summary.availableCopies],
    ['Active Members', summary.activeMembers],
    ['Books Borrowed', summary.activeBorrowings],
    ['Overdue Books', summary.overdueBorrowings],
    ['Active Reservations', summary.activeReservations],
  ]

  return (
    <main>
      <section className="dashboard-welcome">
        <h1>Dashboard</h1>
        <p>Live overview of your library.</p>
      </section>
      <section className="stat-grid">
        {cards.map(([label, value]) => (
          <article className="stat-card" key={label}>
            <p className="stat-label">{label}</p>
            <p className="stat-number">{value}</p>
          </article>
        ))}
      </section>
    </main>
  )
}

export default DashboardPage
