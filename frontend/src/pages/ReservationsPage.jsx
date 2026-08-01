import { useCallback, useEffect, useState } from 'react'
import { apiRequest } from '../api/apiClient'
import './ReservationsPage.css'

function ReservationsPage() {
  const [reservations, setReservations] = useState([])
  const [members, setMembers] = useState([])
  const [books, setBooks] = useState([])
  const [search, setSearch] = useState('')
  const [showForm, setShowForm] = useState(false)
  const [form, setForm] = useState({ memberId: '', bookId: '' })
  const [error, setError] = useState('')
  const load = useCallback(async () => {
    try {
      const [reservationData, memberData, bookData] = await Promise.all([apiRequest('/reservations'), apiRequest('/members'), apiRequest('/books')])
      setReservations(reservationData); setMembers(memberData.filter((member) => member.isActive)); setBooks(bookData)
    } catch (requestError) { setError(requestError.message) }
  }, [])
  useEffect(() => { load() }, [load])
  async function submit(event) {
    event.preventDefault()
    try { await apiRequest('/reservations', { method: 'POST', body: JSON.stringify(form) }); setForm({ memberId: '', bookId: '' }); setShowForm(false); setError(''); await load() } catch (requestError) { setError(requestError.message) }
  }
  async function transition(id, action) {
    try { await apiRequest(`/reservations/${id}/${action}`, { method: 'PATCH' }); await load() } catch (requestError) { setError(requestError.message) }
  }
  const filtered = reservations.filter((reservation) => `${reservation.memberName} ${reservation.memberNumber} ${reservation.bookTitle} ${reservation.isbn}`.toLowerCase().includes(search.toLowerCase()))
  return <main><header className="reservation-header"><div><h1>Reservation Queue</h1><p>Manage book waiting lists.</p></div><button className="reservation-primary-button" onClick={() => setShowForm(true)}>Add Reservation</button></header>
    {showForm && <section className="reservation-form-card"><div className="reservation-form-heading"><h2>Add Reservation</h2></div><form onSubmit={submit}>{error && <div className="reservation-form-error">{error}</div>}<div className="reservation-form-grid"><div className="form-group"><label htmlFor="reservation-member">Member</label><select id="reservation-member" value={form.memberId} onChange={(event) => setForm({ ...form, memberId: event.target.value })} required><option value="">Select member</option>{members.map((member) => <option key={member.id} value={member.id}>{member.memberNumber} — {member.fullName}</option>)}</select></div><div className="form-group"><label htmlFor="reservation-book">Unavailable book</label><select id="reservation-book" value={form.bookId} onChange={(event) => setForm({ ...form, bookId: event.target.value })} required><option value="">Select book</option>{books.filter((book) => book.availableCopies === 0).map((book) => <option key={book.id} value={book.id}>{book.title}</option>)}</select></div></div><div className="reservation-form-actions"><button className="reservation-secondary-button" type="button" onClick={() => setShowForm(false)}>Cancel</button><button className="reservation-primary-button" type="submit">Reserve</button></div></form></section>}
    {error && !showForm && <p role="alert">{error}</p>}<section className="reservation-card"><div className="reservation-toolbar"><input className="reservation-search" placeholder="Search reservations" value={search} onChange={(event) => setSearch(event.target.value)} /><p>{filtered.length} reservation(s)</p></div><div className="reservation-table-container"><table className="reservation-table"><thead><tr><th>Queue</th><th>Member</th><th>Book</th><th>Requested</th><th>Status</th><th>Actions</th></tr></thead><tbody>{filtered.map((reservation) => <tr key={reservation.id}><td><span className="queue-position">{reservation.queuePosition}</span></td><td>{reservation.memberName}<small>{reservation.memberNumber}</small></td><td>{reservation.bookTitle}<small>{reservation.isbn}</small></td><td>{new Date(reservation.requestedAtUtc).toLocaleDateString()}</td><td>{reservation.status}</td><td><div className="reservation-actions">{reservation.status === 'Waiting' && <button className="ready-button" onClick={() => transition(reservation.id, 'ready')}>Ready</button>}{reservation.status === 'Ready' && <button className="ready-button" onClick={() => transition(reservation.id, 'fulfill')}>Fulfill</button>}{!['Cancelled', 'Fulfilled'].includes(reservation.status) && <button className="reservation-delete-button" onClick={() => transition(reservation.id, 'cancel')}>Cancel</button>}</div></td></tr>)}</tbody></table></div>{!filtered.length && <p className="reservation-empty-message">No reservations found.</p>}</section>
  </main>
}

export default ReservationsPage
