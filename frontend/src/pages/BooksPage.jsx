import { useState } from 'react'
import './BooksPage.css'

const initialBooks = [
    {
        id: 1,
        title: 'Clean Code',
        author: 'Robert C. Martin',
        isbn: '9780132350884',
        category: 'Software Engineering',
        status: 'Available',
    },
    {
        id: 2,
        title: 'The Pragmatic Programmer',
        author: 'Andrew Hunt',
        isbn: '9780135957059',
        category: 'Software Engineering',
        status: 'Borrowed',
    },
    {
        id: 3,
        title: 'Atomic Habits',
        author: 'James Clear',
        isbn: '9780735211292',
        category: 'Self Development',
        status: 'Available',
    },
]

function BooksPage() {
    const [books, setBooks] = useState(initialBooks)
    const [searchText, setSearchText] = useState('')
    const [showForm, setShowForm] = useState(false)
    const [editingBookId, setEditingBookId] = useState(null)

    const [title, setTitle] = useState('')
    const [author, setAuthor] = useState('')
    const [isbn, setIsbn] = useState('')
    const [category, setCategory] = useState('')
    const [error, setError] = useState('')

    function handleSaveBook(event) {
        event.preventDefault()
        setError('')

        if (
            title === '' ||
            author === '' ||
            isbn === '' ||
            category === ''
        ) {
            setError('Please complete all fields.')
            return
        }

        const isbnAlreadyExists = books.some(
            (book) =>
                book.isbn === isbn &&
                book.id !== editingBookId
        )

        if (isbnAlreadyExists) {
            setError('A book with this ISBN already exists.')
            return
        }

        if (editingBookId !== null) {
            const updatedBooks = books.map((book) => {
                if (book.id === editingBookId) {
                    return {
                        ...book,
                        title: title,
                        author: author,
                        isbn: isbn,
                        category: category,
                    }
                }

                return book
            })

            setBooks(updatedBooks)
        } else {
            const newBook = {
                id: Date.now(),
                title: title,
                author: author,
                isbn: isbn,
                category: category,
                status: 'Available',
            }

            setBooks([...books, newBook])
        }

        setTitle('')
        setAuthor('')
        setIsbn('')
        setCategory('')
        setEditingBookId(null)
        setShowForm(false)
    }
    function handleEditBook(book) {
        setTitle(book.title)
        setAuthor(book.author)
        setIsbn(book.isbn)
        setCategory(book.category)

        setEditingBookId(book.id)
        setError('')
        setShowForm(true)

        window.scrollTo({
            top: 0,
            behavior: 'smooth',
        })
    }

    function handleDeleteBook(bookId) {
        const confirmed = window.confirm(
            'Are you sure you want to delete this book?'
        )

        if (!confirmed) {
            return
        }

        const remainingBooks = books.filter(
            (book) => book.id !== bookId
        )

        setBooks(remainingBooks)
    }

    function handleCancel() {
        setTitle('')
        setAuthor('')
        setIsbn('')
        setCategory('')
        setEditingBookId(null)
        setError('')
        setShowForm(false)
    }
    function handleShowAddForm() {
        setTitle('')
        setAuthor('')
        setIsbn('')
        setCategory('')
        setEditingBookId(null)
        setError('')
        setShowForm(true)
    }

    const filteredBooks = books.filter((book) => {
        const search = searchText.toLowerCase()

        return (
            book.title.toLowerCase().includes(search) ||
            book.author.toLowerCase().includes(search) ||
            book.isbn.includes(search)
        )
    })

    return (
        <main>
            <header className="page-header">
                <div>
                    <h1>Book Management</h1>
                    <p>View and manage the books in your library.</p>
                </div>

                <button
                    className="primary-button"
                    type="button"
                    onClick={handleShowAddForm}
                >
                    Add Book
                </button>
            </header>

            {showForm && (
                <section className="book-form-card">
                    <div className="form-heading">
                        <h2>{editingBookId !== null ? 'Edit Book' : 'Add New Book'}</h2>
                        <p>
                            {editingBookId !== null
                                ? 'Update the information for this book.'
                                : 'Enter the information for the new book.'}
                        </p>
                    </div>

                    <form onSubmit={handleSaveBook}>
                        {error && (
                            <div className="form-error" role="alert">
                                {error}
                            </div>
                        )}

                        <div className="book-form-grid">
                            <div className="form-group">
                                <label htmlFor="book-title">Title</label>

                                <input
                                    id="book-title"
                                    type="text"
                                    placeholder="Enter book title"
                                    value={title}
                                    onChange={(event) => setTitle(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="book-author">Author</label>

                                <input
                                    id="book-author"
                                    type="text"
                                    placeholder="Enter author name"
                                    value={author}
                                    onChange={(event) => setAuthor(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="book-isbn">ISBN</label>

                                <input
                                    id="book-isbn"
                                    type="text"
                                    placeholder="Enter ISBN"
                                    value={isbn}
                                    onChange={(event) => setIsbn(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="book-category">Category</label>

                                <input
                                    id="book-category"
                                    type="text"
                                    placeholder="Enter category"
                                    value={category}
                                    onChange={(event) => setCategory(event.target.value)}
                                />
                            </div>
                        </div>

                        <div className="form-actions">
                            <button
                                className="secondary-button"
                                type="button"
                                onClick={handleCancel}
                            >
                                Cancel
                            </button>

                            <button className="primary-button" type="submit">
                                {editingBookId !== null ? 'Update Book' : 'Save Book'}
                            </button>
                        </div>
                    </form>
                </section>
            )}

            <section className="books-section">
                <div className="books-toolbar">
                    <input
                        className="search-input"
                        type="search"
                        placeholder="Search by title, author, or ISBN"
                        value={searchText}
                        onChange={(event) => setSearchText(event.target.value)}
                    />

                    <p>{filteredBooks.length} book(s) found</p>
                </div>

                <div className="table-container">
                    <table className="books-table">
                        <thead>
                            <tr>
                                <th>Title</th>
                                <th>Author</th>
                                <th>ISBN</th>
                                <th>Category</th>
                                <th>Status</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredBooks.map((book) => (
                                <tr key={book.id}>
                                    <td>{book.title}</td>
                                    <td>{book.author}</td>
                                    <td>{book.isbn}</td>
                                    <td>{book.category}</td>

                                    <td>
                                        <span
                                            className={`book-status ${book.status.toLowerCase()}`}
                                        >
                                            {book.status}
                                        </span>
                                    </td>

                                    <td>
                                        <div className="table-actions">
                                            <button
                                                className="action-button"
                                                type="button"
                                                onClick={() => handleEditBook(book)}
                                            >
                                                Edit
                                            </button>

                                            <button
                                                className="delete-button"
                                                type="button"
                                                onClick={() => handleDeleteBook(book.id)}
                                            >
                                                Delete
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    {filteredBooks.length === 0 && (
                        <p className="empty-message">
                            No books match your search.
                        </p>
                    )}
                </div>
            </section>
        </main>
    )
}

export default BooksPage