import { useCallback, useEffect, useState } from 'react'
import { apiRequest } from '../api/apiClient'
import { useAuth } from '../auth/AuthContext'
import './BooksPage.css'

const emptyForm = { title: '', author: '', isbn: '', category: '', branchId: '', totalCopies: 1 }

function BooksPage() {
  const { user } = useAuth()
  const [books, setBooks] = useState([])
  const [branches, setBranches] = useState([])
  const [search, setSearch] = useState('')
  const [form, setForm] = useState(emptyForm)
  const [editingId, setEditingId] = useState(null)
  const [showForm, setShowForm] = useState(false)
  const [error, setError] = useState('')

  const load = useCallback(async () => {
    try {
      const [bookData, branchData] = await Promise.all([apiRequest('/books'), apiRequest('/branches')])
      setBooks(bookData)
      setBranches(branchData)
    } catch (requestError) { setError(requestError.message) }
  }, [])

  useEffect(() => { load() }, [load])
  function change(event) { setForm({ ...form, [event.target.name]: event.target.value }) }
  function close() { setForm(emptyForm); setEditingId(null); setShowForm(false); setError('') }

  async function submit(event) {
    event.preventDefault()
    try {
      const body = editingId
        ? { title: form.title, author: form.author, category: form.category, totalCopies: Number(form.totalCopies) }
        : { ...form, totalCopies: Number(form.totalCopies) }
      await apiRequest(editingId ? `/books/${editingId}` : '/books', { method: editingId ? 'PUT' : 'POST', body: JSON.stringify(body) })
      close(); await load()
    } catch (requestError) { setError(requestError.message) }
  }

  function edit(book) {
    setForm({ title: book.title, author: book.author, isbn: book.isbn, category: book.category, branchId: book.branchId, totalCopies: book.totalCopies })
    setEditingId(book.id); setShowForm(true)
  }

  async function remove(id) {
    if (!window.confirm('Delete this book?')) return
    try { await apiRequest(`/books/${id}`, { method: 'DELETE' }); await load() } catch (requestError) { setError(requestError.message) }
  }

  const filtered = books.filter((book) => `${book.title} ${book.author} ${book.isbn}`.toLowerCase().includes(search.toLowerCase()))

  return <main>
    <header className="page-header"><div><h1>Books</h1><p>Manage the library catalogue and inventory.</p></div><button className="primary-button" onClick={() => setShowForm(true)}>Add Book</button></header>
    {showForm && <section className="book-form-card"><div className="form-heading"><h2>{editingId ? 'Edit Book' : 'Add Book'}</h2></div><form onSubmit={submit}>{error && <div className="form-error">{error}</div>}<div className="book-form-grid">
      {['title', 'author', 'isbn', 'category'].map((field) => <div className="form-group" key={field}><label htmlFor={`book-${field}`}>{field.toUpperCase()}</label><input id={`book-${field}`} name={field} value={form[field]} onChange={change} disabled={editingId && field === 'isbn'} required /></div>)}
      <div className="form-group"><label htmlFor="book-branch">Branch</label><select id="book-branch" name="branchId" value={form.branchId} onChange={change} disabled={Boolean(editingId)} required><option value="">Select branch</option>{branches.map((branch) => <option key={branch.id} value={branch.id}>{branch.name}</option>)}</select></div>
      <div className="form-group"><label htmlFor="book-copies">Total copies</label><input id="book-copies" name="totalCopies" type="number" min="1" value={form.totalCopies} onChange={change} required /></div>
    </div><div className="form-actions"><button className="secondary-button" type="button" onClick={close}>Cancel</button><button className="primary-button" type="submit">Save</button></div></form></section>}
    {error && !showForm && <p role="alert">{error}</p>}
    <section className="books-section"><div className="books-toolbar"><input className="search-input" placeholder="Search by title, author, or ISBN" value={search} onChange={(event) => setSearch(event.target.value)} /><p>{filtered.length} book(s)</p></div><div className="table-container"><table className="books-table"><thead><tr><th>Title</th><th>Author</th><th>ISBN</th><th>Category</th><th>Available</th><th>Actions</th></tr></thead><tbody>{filtered.map((book) => <tr key={book.id}><td>{book.title}</td><td>{book.author}</td><td>{book.isbn}</td><td>{book.category}</td><td>{book.availableCopies} / {book.totalCopies}</td><td><div className="table-actions"><button className="action-button" onClick={() => edit(book)}>Edit</button>{user.role === 'Admin' && <button className="delete-button" onClick={() => remove(book.id)}>Delete</button>}</div></td></tr>)}</tbody></table></div>{!filtered.length && <p className="empty-message">No books found.</p>}</section>
  </main>
}

export default BooksPage
