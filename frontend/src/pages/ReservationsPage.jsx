import { useState } from 'react'
import './ReservationsPage.css'
const reservationMembers = [
    {
        id: 1,
        memberNumber: 'MEM-001',
        name: 'Ayesha Rahman',
    },
    {
        id: 2,
        memberNumber: 'MEM-002',
        name: 'Tanvir Hasan',
    },
    {
        id: 3,
        memberNumber: 'MEM-003',
        name: 'Nusrat Jahan',
    },
]

const reservableBooks = [
    {
        id: 1,
        isbn: '9780132350884',
        title: 'Clean Code',
    },
    {
        id: 2,
        isbn: '9780135957059',
        title: 'The Pragmatic Programmer',
    },
    {
        id: 3,
        isbn: '9780262046305',
        title: 'Introduction to Algorithms',
    },
]
const initialReservations = [
    {
        id: 1,
        memberNumber: 'MEM-001',
        memberName: 'Ayesha Rahman',
        bookTitle: 'Clean Code',
        isbn: '9780132350884',
        requestedDate: '2026-07-25',
        position: 1,
        status: 'Ready',
    },
    {
        id: 2,
        memberNumber: 'MEM-002',
        memberName: 'Tanvir Hasan',
        bookTitle: 'Clean Code',
        isbn: '9780132350884',
        requestedDate: '2026-07-26',
        position: 2,
        status: 'Waiting',
    },
    {
        id: 3,
        memberNumber: 'MEM-003',
        memberName: 'Nusrat Jahan',
        bookTitle: 'Introduction to Algorithms',
        isbn: '9780262046305',
        requestedDate: '2026-07-28',
        position: 1,
        status: 'Waiting',
    },
]

function ReservationsPage() {
    const [reservations, setReservations] = useState(
        initialReservations
    )

    const [searchText, setSearchText] = useState('')
    const [showForm, setShowForm] = useState(false)
    const [selectedMemberId, setSelectedMemberId] = useState('')
    const [selectedBookId, setSelectedBookId] = useState('')
    const [requestedDate, setRequestedDate] = useState('')
    const [error, setError] = useState('')

    function handleAddReservation(event) {
        event.preventDefault()
        setError('')

        if (
            selectedMemberId === '' ||
            selectedBookId === '' ||
            requestedDate === ''
        ) {
            setError('Please complete all fields.')
            return
        }

        const selectedMember = reservationMembers.find(
            (member) => member.id === Number(selectedMemberId)
        )

        const selectedBook = reservableBooks.find(
            (book) => book.id === Number(selectedBookId)
        )

        const reservationExists = reservations.some(
            (reservation) =>
                reservation.memberNumber === selectedMember.memberNumber &&
                reservation.isbn === selectedBook.isbn
        )

        if (reservationExists) {
            setError('This member has already reserved this book.')
            return
        }

        const reservationsForBook = reservations.filter(
            (reservation) => reservation.isbn === selectedBook.isbn
        )

        let nextPosition = 1

        if (reservationsForBook.length > 0) {
            const positions = reservationsForBook.map(
                (reservation) => reservation.position
            )

            nextPosition = Math.max(...positions) + 1
        }

        const newReservation = {
            id: Date.now(),
            memberNumber: selectedMember.memberNumber,
            memberName: selectedMember.name,
            bookTitle: selectedBook.title,
            isbn: selectedBook.isbn,
            requestedDate: requestedDate,
            position: nextPosition,
            status: 'Waiting',
        }

        setReservations([...reservations, newReservation])
        resetReservationForm()
    }

    function resetReservationForm() {
        setSelectedMemberId('')
        setSelectedBookId('')
        setRequestedDate('')
        setError('')
        setShowForm(false)
    }

    function handleMarkReady(reservationId) {
        const updatedReservations = reservations.map(
            (reservation) => {
                if (reservation.id === reservationId) {
                    return {
                        ...reservation,
                        status: 'Ready',
                    }
                }

                return reservation
            }
        )

        setReservations(updatedReservations)
    }

    function handleCancelReservation(reservationId) {
        const confirmed = window.confirm(
            'Are you sure you want to cancel this reservation?'
        )

        if (!confirmed) {
            return
        }

        const remainingReservations = reservations.filter(
            (reservation) => reservation.id !== reservationId
        )

        setReservations(remainingReservations)
    }

    const filteredReservations = reservations.filter(
        (reservation) => {
            const search = searchText.toLowerCase()

            return (
                reservation.memberName.toLowerCase().includes(search) ||
                reservation.memberNumber.toLowerCase().includes(search) ||
                reservation.bookTitle.toLowerCase().includes(search) ||
                reservation.isbn.includes(search)
            )
        }
    )

    return (
        <main>
            <header className="reservation-header">
                <div>
                    <h1>Reservation Queue</h1>
                    <p>Manage member reservations and queue positions.</p>
                </div>

                <button
                    className="reservation-primary-button"
                    type="button"
                    onClick={() => setShowForm(true)}
                >
                    Add Reservation
                </button>
            </header>
            {showForm && (
                <section className="reservation-form-card">
                    <div className="reservation-form-heading">
                        <h2>Add Reservation</h2>
                        <p>Add a member to a book’s reservation queue.</p>
                    </div>

                    <form onSubmit={handleAddReservation}>
                        {error && (
                            <div className="reservation-form-error" role="alert">
                                {error}
                            </div>
                        )}

                        <div className="reservation-form-grid">
                            <div className="form-group">
                                <label htmlFor="reservation-member">Member</label>

                                <select
                                    id="reservation-member"
                                    value={selectedMemberId}
                                    onChange={(event) =>
                                        setSelectedMemberId(event.target.value)
                                    }
                                >
                                    <option value="">Select a member</option>

                                    {reservationMembers.map((member) => (
                                        <option key={member.id} value={member.id}>
                                            {member.memberNumber} — {member.name}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="form-group">
                                <label htmlFor="reservation-book">Book</label>

                                <select
                                    id="reservation-book"
                                    value={selectedBookId}
                                    onChange={(event) =>
                                        setSelectedBookId(event.target.value)
                                    }
                                >
                                    <option value="">Select a book</option>

                                    {reservableBooks.map((book) => (
                                        <option key={book.id} value={book.id}>
                                            {book.title} — {book.isbn}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="form-group">
                                <label htmlFor="requested-date">
                                    Requested date
                                </label>

                                <input
                                    id="requested-date"
                                    type="date"
                                    value={requestedDate}
                                    onChange={(event) =>
                                        setRequestedDate(event.target.value)
                                    }
                                />
                            </div>
                        </div>

                        <div className="reservation-form-actions">
                            <button
                                className="reservation-secondary-button"
                                type="button"
                                onClick={resetReservationForm}
                            >
                                Cancel
                            </button>

                            <button
                                className="reservation-primary-button"
                                type="submit"
                            >
                                Save Reservation
                            </button>
                        </div>
                    </form>
                </section>
            )}
            <section className="reservation-card">
                <div className="reservation-toolbar">
                    <input
                        className="reservation-search"
                        type="search"
                        placeholder="Search by member, book, or ISBN"
                        value={searchText}
                        onChange={(event) => setSearchText(event.target.value)}
                    />

                    <p>{filteredReservations.length} reservation(s)</p>
                </div>

                <div className="reservation-table-container">
                    <table className="reservation-table">
                        <thead>
                            <tr>
                                <th>Position</th>
                                <th>Member</th>
                                <th>Book</th>
                                <th>Requested</th>
                                <th>Status</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredReservations.map((reservation) => (
                                <tr key={reservation.id}>
                                    <td>
                                        <span className="queue-position">
                                            #{reservation.position}
                                        </span>
                                    </td>

                                    <td>
                                        <strong>{reservation.memberName}</strong>
                                        <small>{reservation.memberNumber}</small>
                                    </td>

                                    <td>
                                        <strong>{reservation.bookTitle}</strong>
                                        <small>{reservation.isbn}</small>
                                    </td>

                                    <td>{reservation.requestedDate}</td>

                                    <td>
                                        <span
                                            className={`reservation-status ${reservation.status.toLowerCase()}`}
                                        >
                                            {reservation.status}
                                        </span>
                                    </td>

                                    <td>
                                        <div className="reservation-actions">
                                            {reservation.status === 'Waiting' && (
                                                <button
                                                    className="ready-button"
                                                    type="button"
                                                    onClick={() =>
                                                        handleMarkReady(reservation.id)
                                                    }
                                                >
                                                    Mark Ready
                                                </button>
                                            )}

                                            <button
                                                className="reservation-delete-button"
                                                type="button"
                                                onClick={() =>
                                                    handleCancelReservation(reservation.id)
                                                }
                                            >
                                                Cancel
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    {filteredReservations.length === 0 && (
                        <p className="reservation-empty-message">
                            No reservations match your search.
                        </p>
                    )}
                </div>
            </section>
        </main>
    )
}

export default ReservationsPage