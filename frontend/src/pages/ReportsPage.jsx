import { useCallback, useEffect, useState } from 'react'
import { apiRequest } from '../api/apiClient'
import './ReportsPage.css'

function toDateInput(date) { return date.toISOString().slice(0, 10) }

function ReportsPage() {
  const now = new Date()
  const [startDate, setStartDate] = useState(toDateInput(new Date(now.getFullYear(), now.getMonth(), 1)))
  const [endDate, setEndDate] = useState(toDateInput(now))
  const [report, setReport] = useState(null)
  const [message, setMessage] = useState('')

  const load = useCallback(async () => {
    try {
      const query = new URLSearchParams({ startAtUtc: `${startDate}T00:00:00Z`, endAtUtc: `${endDate}T23:59:59Z` })
      setReport(await apiRequest(`/reports?${query}`)); setMessage('')
    } catch (requestError) { setMessage(requestError.message) }
  }, [startDate, endDate])

  useEffect(() => { load() }, [load])

  function submit(event) { event.preventDefault(); load() }
  if (!report && !message) return <p>Loading reports...</p>

  return <main><header className="reports-header"><div><h1>Reports</h1><p>Review live library activity.</p></div><button className="print-button" onClick={() => window.print()}>Print Report</button></header>
    {report && <section className="report-stats"><article className="report-stat-card"><p>Total Borrowings</p><strong>{report.totalBorrowings}</strong></article><article className="report-stat-card"><p>Total Returns</p><strong>{report.totalReturns}</strong></article><article className="report-stat-card"><p>Overdue Books</p><strong>{report.currentOverdueBooks}</strong></article><article className="report-stat-card"><p>New Members</p><strong>{report.newMembers}</strong></article></section>}
    <section className="report-filter-card"><div className="report-section-heading"><h2>Date Range</h2></div><form className="report-filter-form" onSubmit={submit}><div className="form-group"><label htmlFor="report-start">Start date</label><input id="report-start" type="date" value={startDate} onChange={(event) => setStartDate(event.target.value)} /></div><div className="form-group"><label htmlFor="report-end">End date</label><input id="report-end" type="date" value={endDate} onChange={(event) => setEndDate(event.target.value)} /></div><button className="report-primary-button" type="submit">Generate</button></form>{message && <p className="report-message">{message}</p>}</section>
    {report && <section className="report-results-card"><div className="report-section-heading"><h2>Currently Overdue</h2></div><div className="report-table-container"><table className="report-table"><thead><tr><th>Member</th><th>Book</th><th>Due Date</th><th>Days Overdue</th></tr></thead><tbody>{report.overdueBooks.map((record) => <tr key={record.borrowRecordId}><td><strong>{record.memberName}</strong><small>{record.memberNumber}</small></td><td>{record.bookTitle}</td><td>{new Date(record.dueAtUtc).toLocaleDateString()}</td><td><span className="overdue-days">{record.daysOverdue} day(s)</span></td></tr>)}</tbody></table></div></section>}
  </main>
}

export default ReportsPage
