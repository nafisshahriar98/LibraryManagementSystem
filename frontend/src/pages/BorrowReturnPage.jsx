import { useState } from 'react'
import './BorrowReturnPage.css'
const availableMembers = [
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

const availableBooks = [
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
        isbn: '9780735211292',
        title: 'Atomic Habits',
    },
]
const initialBorrowRecords = [
    {
        id: 1,
        memberNumber: 'MEM-001',
        memberName: 'Ayesha Rahman',
        bookTitle: 'Clean Code',
        isbn: '9780132350884',
        borrowedDate: '2026-07-20',
        dueDate: '2026-08-03',
        returnedDate: '',
        status: 'Borrowed',
    },
    {
        id: 2,
        memberNumber: 'MEM-002',
        memberName: 'Tanvir Hasan',
        bookTitle: 'Atomic Habits',
        isbn: '9780735211292',
        borrowedDate: '2026-07-10',
        dueDate: '2026-07-24',
        returnedDate: '',
        status: 'Overdue',
    },
    {
        id: 3,
        memberNumber: 'MEM-003',
        memberName: 'Nusrat Jahan',
        bookTitle: 'The Pragmatic Programmer',
        isbn: '9780135957059',
        borrowedDate: '2026-07-01',
        dueDate: '2026-07-15',
        returnedDate: '2026-07-14',
        status: 'Returned',
    },
]

function BorrowReturnPage() {

    const [borrowRecords, setBorrowRecords] = useState(initialBorrowRecords)
    const [searchText, setSearchText] = useState('')
    const [showForm, setShowForm] = useState(false)
    const [selectedMemberId, setSelectedMemberId] = useState('')
    const [selectedBookId, setSelectedBookId] = useState('')
    const [borrowedDate, setBorrowedDate] = useState('')
    const [dueDate, setDueDate] = useState('')
    const [error, setError] = useState('')

    function handleBorrowBook(event) {
        event.preventDefault()
        setError('')

        if (
            selectedMemberId === '' ||
            selectedBookId === '' ||
            borrowedDate === '' ||
            dueDate === ''
        ) {
            setError('Please complete all fields.')
            return
        }

        if (dueDate <= borrowedDate) {
            setError('The due date must be after the borrowed date.')
            return
        }

        const selectedMember = availableMembers.find(
            (member) => member.id === Number(selectedMemberId)
        )

        const selectedBook = availableBooks.find(
            (book) => book.id === Number(selectedBookId)
        )

        const newRecord = {
            id: Date.now(),
            memberNumber: selectedMember.memberNumber,
            memberName: selectedMember.name,
            bookTitle: selectedBook.title,
            isbn: selectedBook.isbn,
            borrowedDate: borrowedDate,
            dueDate: dueDate,
            returnedDate: '',
            status: 'Borrowed',
        }

        setBorrowRecords([...borrowRecords, newRecord])
        resetBorrowForm()
    }

    function resetBorrowForm() {
        setSelectedMemberId('')
        setSelectedBookId('')
        setBorrowedDate('')
        setDueDate('')
        setError('')
        setShowForm(false)
    }

    function handleReturnBook(recordId) {
        const confirmed = window.confirm(
            'Confirm that this book has been returned?'
        )

        if (!confirmed) {
            return
        }

        const today = new Date().toISOString().split('T')[0]

        const updatedRecords = borrowRecords.map((record) => {
            if (record.id === recordId) {
                return {
                    ...record,
                    returnedDate: today,
                    status: 'Returned',
                }
            }

            return record
        })

        setBorrowRecords(updatedRecords)
    }

    const filteredRecords = borrowRecords.filter((record) => {
        const search = searchText.toLowerCase()

        return (
            record.memberName.toLowerCase().includes(search) ||
            record.memberNumber.toLowerCase().includes(search) ||
            record.bookTitle.toLowerCase().includes(search) ||
            record.isbn.includes(search)
        )
    })

    return (
        <main>
            <header className="borrow-header">
                <div>
                    <h1>Borrow & Return</h1>
                    <p>Manage borrowed books and process returns.</p>
                </div>

                <button
                    className="borrow-primary-button"
                    type="button"
                    onClick={() => setShowForm(true)}
                >
                    Borrow Book
                </button>
            </header>

            {showForm && (
                <section className="borrow-form-card">
                    <div className="borrow-form-heading">
                        <h2>Borrow Book</h2>
                        <p>Assign an available book to an active member.</p>
                    </div>

                    <form onSubmit={handleBorrowBook}>
                        {error && (
                            <div className="borrow-form-error" role="alert">
                                {error}
                            </div>
                        )}

                        <div className="borrow-form-grid">
                            <div className="form-group">
                                <label htmlFor="borrow-member">Member</label>

                                <select
                                    id="borrow-member"
                                    value={selectedMemberId}
                                    onChange={(event) =>
                                        setSelectedMemberId(event.target.value)
                                    }
                                >
                                    <option value="">Select a member</option>

                                    {availableMembers.map((member) => (
                                        <option key={member.id} value={member.id}>
                                            {member.memberNumber} — {member.name}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="form-group">
                                <label htmlFor="borrow-book">Book</label>

                                <select
                                    id="borrow-book"
                                    value={selectedBookId}
                                    onChange={(event) =>
                                        setSelectedBookId(event.target.value)
                                    }
                                >
                                    <option value="">Select a book</option>

                                    {availableBooks.map((book) => (
                                        <option key={book.id} value={book.id}>
                                            {book.title} — {book.isbn}
                                        </option>
                                    ))}
                                </select>
                            </div>

                            <div className="form-group">
                                <label htmlFor="borrowed-date">Borrowed date</label>

                                <input
                                    id="borrowed-date"
                                    type="date"
                                    value={borrowedDate}
                                    onChange={(event) =>
                                        setBorrowedDate(event.target.value)
                                    }
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="due-date">Due date</label>

                                <input
                                    id="due-date"
                                    type="date"
                                    value={dueDate}
                                    onChange={(event) => setDueDate(event.target.value)}
                                />
                            </div>
                        </div>

                        <div className="borrow-form-actions">
                            <button
                                className="borrow-secondary-button"
                                type="button"
                                onClick={resetBorrowForm}
                            >
                                Cancel
                            </button>

                            <button
                                className="borrow-primary-button"
                                type="submit"
                            >
                                Confirm Borrow
                            </button>
                        </div>
                    </form>
                </section>
            )}
            <section className="borrow-card">
                <div className="borrow-toolbar">
                    <input
                        className="borrow-search"
                        type="search"
                        placeholder="Search by member, book, or ISBN"
                        value={searchText}
                        onChange={(event) => setSearchText(event.target.value)}
                    />

                    <p>{filteredRecords.length} record(s) found</p>
                </div>

                <div className="borrow-table-container">
                    <table className="borrow-table">
                        <thead>
                            <tr>
                                <th>Member</th>
                                <th>Book</th>
                                <th>Borrowed</th>
                                <th>Due Date</th>
                                <th>Returned</th>
                                <th>Status</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredRecords.map((record) => (
                                <tr key={record.id}>
                                    <td>
                                        <strong>{record.memberName}</strong>
                                        <small>{record.memberNumber}</small>
                                    </td>

                                    <td>
                                        <strong>{record.bookTitle}</strong>
                                        <small>{record.isbn}</small>
                                    </td>

                                    <td>{record.borrowedDate}</td>
                                    <td>{record.dueDate}</td>
                                    <td>{record.returnedDate || '—'}</td>

                                    <td>
                                        <span
                                            className={`borrow-status ${record.status.toLowerCase()}`}
                                        >
                                            {record.status}
                                        </span>
                                    </td>

                                    <td>
                                        {record.status !== 'Returned' ? (
                                            <button
                                                className="return-button"
                                                type="button"
                                                onClick={() => handleReturnBook(record.id)}
                                            >
                                                Return
                                            </button>
                                        ) : (
                                            <span className="completed-text">
                                                Completed
                                            </span>
                                        )}
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    {filteredRecords.length === 0 && (
                        <p className="borrow-empty-message">
                            No borrowing records match your search.
                        </p>
                    )}
                </div>
            </section>
        </main>
    )
}

export default BorrowReturnPage