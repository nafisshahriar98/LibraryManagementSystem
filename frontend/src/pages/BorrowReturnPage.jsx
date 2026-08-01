import { useCallback, useEffect, useState } from 'react'
import { apiRequest } from '../api/apiClient'
import './BorrowReturnPage.css'

function BorrowReturnPage() {
  const [records, setRecords] = useState([])
  const [members, setMembers] = useState([])
  const [books, setBooks] = useState([])
  const [search, setSearch] = useState('')
  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState({ memberId: '', bookId: '', dueAtUtc: '' })
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    try {
      const [recordData, memberData, bookData] = await Promise.all([
        apiRequest('/borrow-records'), apiRequest('/members'), apiRequest('/books'),
      ])
      setRecords(recordData); setMembers(memberData.filter((member) => member.isActive)); setBooks(bookData)
    } catch (requestError) { setError(requestError.message) }
  }, [])

  useEffect(() => { load() }, [load])

  async function submit(event) {
    event.preventDefault()
    try {
      await apiRequest('/borrow-records', {
        method: 'POST',
        body: JSON.stringify({ ...form, dueAtUtc: new Date(`${form.dueAtUtc}T23:59:59Z`).toISOString() }),
      })
      setForm({ memberId: '', bookId: '', dueAtUtc: '' }); setShowForm(false); setError(''); await load()
    } catch (requestError) { setError(requestError.message) }
  }

  async function returnBook(id) {
    if (!window.confirm('Confirm that this book was returned?')) return
    try { await apiRequest(`/borrow-records/${id}/return`, { method: 'PATCH' }); await load() } catch (requestError) { setError(requestError.message) }
  }

  const filtered = records.filter((record) => `${record.memberName} ${record.memberNumber} ${record.bookTitle} ${record.isbn}`.toLowerCase().includes(search.toLowerCase()))

  return <main><header className="borrow-header"><div><h1>Borrow & Return</h1><p>Manage loans and returns.</p></div><button className="borrow-primary-button" onClick={() => setShowForm(true)}>Borrow Book</button></header>
    {showForm && <section className="borrow-form-card"><div className="borrow-form-heading"><h2>Borrow Book</h2></div><form onSubmit={submit}>{error && <div className="borrow-form-error">{error}</div>}<div className="borrow-form-grid">
      <div className="form-group"><label htmlFor="borrow-member">Member</label><select id="borrow-member" value={form.memberId} onChange={(event) => setForm({ ...form, memberId: event.target.value })} required><option value="">Select member</option>{members.map((member) => <option value={member.id} key={member.id}>{member.memberNumber} — {member.fullName}</option>)}</select></div>
      <div className="form-group"><label htmlFor="borrow-book">Book</label><select id="borrow-book" value={form.bookId} onChange={(event) => setForm({ ...form, bookId: event.target.value })} required><option value="">Select available book</option>{books.filter((book) => book.availableCopies > 0).map((book) => <option value={book.id} key={book.id}>{book.title} ({book.availableCopies} available)</option>)}</select></div>
      <div className="form-group"><label htmlFor="borrow-due">Due date</label><input id="borrow-due" type="date" value={form.dueAtUtc} onChange={(event) => setForm({ ...form, dueAtUtc: event.target.value })} required /></div>
    </div><div className="borrow-form-actions"><button className="borrow-secondary-button" type="button" onClick={() => setShowForm(false)}>Cancel</button><button className="borrow-primary-button" type="submit">Borrow</button></div></form></section>}
    {error && !showForm && <p role="alert">{error}</p>}<section className="borrow-card"><div className="borrow-toolbar"><input className="borrow-search" placeholder="Search borrowing records" value={search} onChange={(event) => setSearch(event.target.value)} /><p>{filtered.length} record(s)</p></div><div className="borrow-table-container"><table className="borrow-table"><thead><tr><th>Member</th><th>Book</th><th>Borrowed</th><th>Due</th><th>Status</th><th>Action</th></tr></thead><tbody>{filtered.map((record) => <tr key={record.id}><td>{record.memberName}<small>{record.memberNumber}</small></td><td>{record.bookTitle}<small>{record.isbn}</small></td><td>{new Date(record.borrowedAtUtc).toLocaleDateString()}</td><td>{new Date(record.dueAtUtc).toLocaleDateString()}</td><td>{record.status}</td><td>{record.status === 'Returned' ? <span className="completed-text">Completed</span> : <button className="return-button" onClick={() => returnBook(record.id)}>Return</button>}</td></tr>)}</tbody></table></div>{!filtered.length && <p className="borrow-empty-message">No borrowing records found.</p>}</section>
  </main>
}

export default BorrowReturnPage
