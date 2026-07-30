import { useState } from 'react'
import './ReportsPage.css'

const overdueRecords = [
    {
        id: 1,
        member: 'Tanvir Hasan',
        memberNumber: 'MEM-002',
        book: 'Atomic Habits',
        dueDate: '2026-07-24',
        overdueDays: 6,
    },
    {
        id: 2,
        member: 'Ayesha Rahman',
        memberNumber: 'MEM-001',
        book: 'Clean Architecture',
        dueDate: '2026-07-27',
        overdueDays: 3,
    },
    {
        id: 3,
        member: 'Nusrat Jahan',
        memberNumber: 'MEM-003',
        book: 'Design Patterns',
        dueDate: '2026-07-29',
        overdueDays: 1,
    },
]

function ReportsPage() {
    const [reportType, setReportType] = useState('Overdue Books')
    const [startDate, setStartDate] = useState('2026-07-01')
    const [endDate, setEndDate] = useState('2026-07-30')
    const [message, setMessage] = useState('')

    function handleGenerateReport(event) {
        event.preventDefault()
        setMessage('')

        if (startDate === '' || endDate === '') {
            setMessage('Please select a start date and end date.')
            return
        }

        if (endDate < startDate) {
            setMessage('The end date must be after the start date.')
            return
        }

        setMessage(
            `${reportType} report generated for ${startDate} to ${endDate}.`
        )
    }

    return (
        <main>
            <header className="reports-header">
                <div>
                    <h1>Reports</h1>
                    <p>Review library activity and operational information.</p>
                </div>

                <button
                    className="print-button"
                    type="button"
                    onClick={() => window.print()}
                >
                    Print Report
                </button>
            </header>

            <section className="report-stats">
                <article className="report-stat-card">
                    <p>Total Borrowings</p>
                    <strong>186</strong>
                    <small>This month</small>
                </article>

                <article className="report-stat-card">
                    <p>Total Returns</p>
                    <strong>154</strong>
                    <small>This month</small>
                </article>

                <article className="report-stat-card">
                    <p>Overdue Books</p>
                    <strong>12</strong>
                    <small>Require attention</small>
                </article>

                <article className="report-stat-card">
                    <p>New Members</p>
                    <strong>28</strong>
                    <small>This month</small>
                </article>
            </section>

            <section className="report-filter-card">
                <div className="report-section-heading">
                    <h2>Generate Report</h2>
                    <p>Select the report type and date range.</p>
                </div>

                <form
                    className="report-filter-form"
                    onSubmit={handleGenerateReport}
                >
                    <div className="form-group">
                        <label htmlFor="report-type">Report type</label>

                        <select
                            id="report-type"
                            value={reportType}
                            onChange={(event) =>
                                setReportType(event.target.value)
                            }
                        >
                            <option value="Overdue Books">
                                Overdue Books
                            </option>
                            <option value="Borrowing History">
                                Borrowing History
                            </option>
                            <option value="Popular Books">
                                Popular Books
                            </option>
                            <option value="Member Activity">
                                Member Activity
                            </option>
                        </select>
                    </div>

                    <div className="form-group">
                        <label htmlFor="report-start-date">
                            Start date
                        </label>

                        <input
                            id="report-start-date"
                            type="date"
                            value={startDate}
                            onChange={(event) =>
                                setStartDate(event.target.value)
                            }
                        />
                    </div>

                    <div className="form-group">
                        <label htmlFor="report-end-date">
                            End date
                        </label>

                        <input
                            id="report-end-date"
                            type="date"
                            value={endDate}
                            onChange={(event) =>
                                setEndDate(event.target.value)
                            }
                        />
                    </div>

                    <button
                        className="report-primary-button"
                        type="submit"
                    >
                        Generate
                    </button>
                </form>

                {message && (
                    <p className="report-message">{message}</p>
                )}
            </section>

            <section className="report-results-card">
                <div className="report-section-heading">
                    <h2>Overdue Books</h2>
                    <p>Members who currently have overdue books.</p>
                </div>

                <div className="report-table-container">
                    <table className="report-table">
                        <thead>
                            <tr>
                                <th>Member</th>
                                <th>Book</th>
                                <th>Due Date</th>
                                <th>Days Overdue</th>
                            </tr>
                        </thead>

                        <tbody>
                            {overdueRecords.map((record) => (
                                <tr key={record.id}>
                                    <td>
                                        <strong>{record.member}</strong>
                                        <small>{record.memberNumber}</small>
                                    </td>

                                    <td>{record.book}</td>
                                    <td>{record.dueDate}</td>

                                    <td>
                                        <span className="overdue-days">
                                            {record.overdueDays} day(s)
                                        </span>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            </section>
        </main>
    )
}

export default ReportsPage