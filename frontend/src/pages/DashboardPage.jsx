import './DashboardPage.css'

function DashboardPage() {
  return (
    <main>
      <section className="dashboard-welcome">
        <h1>Dashboard</h1>
        <p>Here is an overview of your library.</p>
      </section>

      <section className="stat-grid">
        <article className="stat-card">
          <p className="stat-label">Total Books</p>
          <p className="stat-number">1,250</p>
        </article>

        <article className="stat-card">
          <p className="stat-label">Active Members</p>
          <p className="stat-number">420</p>
        </article>

        <article className="stat-card">
          <p className="stat-label">Books Borrowed</p>
          <p className="stat-number">186</p>
        </article>

        <article className="stat-card">
          <p className="stat-label">Pending Reservations</p>
          <p className="stat-number">24</p>
        </article>
      </section>
    </main>
  )
}

export default DashboardPage