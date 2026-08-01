import { useCallback, useEffect, useState } from 'react'
import { apiRequest } from '../api/apiClient'
import './BranchesPage.css'

const emptyForm = { name: '', code: '', address: '', phone: '' }

function BranchesPage() {
  const [branches, setBranches] = useState([])
  const [search, setSearch] = useState('')
  const [form, setForm] = useState(emptyForm)
  const [editingId, setEditingId] = useState(null)
  const [showForm, setShowForm] = useState(false)
  const [error, setError] = useState('')

  const loadBranches = useCallback(async () => {
    try {
      setBranches(await apiRequest('/branches'))
    } catch (requestError) {
      setError(requestError.message)
    }
  }, [])

  useEffect(() => { loadBranches() }, [loadBranches])

  function change(event) {
    setForm({ ...form, [event.target.name]: event.target.value })
  }

  function closeForm() {
    setForm(emptyForm)
    setEditingId(null)
    setShowForm(false)
    setError('')
  }

  async function submit(event) {
    event.preventDefault()
    try {
      const path = editingId ? `/branches/${editingId}` : '/branches'
      const body = editingId
        ? { name: form.name, address: form.address, phone: form.phone }
        : form
      await apiRequest(path, {
        method: editingId ? 'PUT' : 'POST',
        body: JSON.stringify(body),
      })
      closeForm()
      await loadBranches()
    } catch (requestError) {
      setError(requestError.message)
    }
  }

  function edit(branch) {
    setForm({ name: branch.name, code: branch.code, address: branch.address, phone: branch.phone })
    setEditingId(branch.id)
    setShowForm(true)
  }

  async function remove(id) {
    if (!window.confirm('Delete this branch?')) return
    try {
      await apiRequest(`/branches/${id}`, { method: 'DELETE' })
      await loadBranches()
    } catch (requestError) {
      setError(requestError.message)
    }
  }

  const filtered = branches.filter((branch) =>
    `${branch.name} ${branch.code} ${branch.address}`.toLowerCase().includes(search.toLowerCase()))

  return (
    <main>
      <header className="branches-header">
        <div><h1>Branches</h1><p>Manage library locations.</p></div>
        <button className="branch-primary-button" onClick={() => setShowForm(true)}>Add Branch</button>
      </header>
      {showForm && (
        <section className="branch-form-card">
          <div className="branch-form-heading"><h2>{editingId ? 'Edit Branch' : 'Add Branch'}</h2></div>
          <form onSubmit={submit}>
            {error && <div className="branch-form-error" role="alert">{error}</div>}
            <div className="branch-form-grid">
              {['name', 'code', 'address', 'phone'].map((field) => (
                <div className="form-group" key={field}>
                  <label htmlFor={`branch-${field}`}>{field[0].toUpperCase() + field.slice(1)}</label>
                  <input id={`branch-${field}`} name={field} value={form[field]} onChange={change} disabled={editingId && field === 'code'} required />
                </div>
              ))}
            </div>
            <div className="branch-form-actions">
              <button className="branch-secondary-button" type="button" onClick={closeForm}>Cancel</button>
              <button className="branch-primary-button" type="submit">Save</button>
            </div>
          </form>
        </section>
      )}
      {error && !showForm && <p role="alert">{error}</p>}
      <section className="branches-card">
        <div className="branches-toolbar"><input className="branch-search" placeholder="Search branches" value={search} onChange={(event) => setSearch(event.target.value)} /><p>{filtered.length} branch(es)</p></div>
        <div className="branches-table-container"><table className="branches-table"><thead><tr><th>Name</th><th>Code</th><th>Address</th><th>Phone</th><th>Status</th><th>Actions</th></tr></thead>
          <tbody>{filtered.map((branch) => <tr key={branch.id}><td>{branch.name}</td><td>{branch.code}</td><td>{branch.address}</td><td>{branch.phone}</td><td>{branch.isActive ? 'Active' : 'Inactive'}</td><td><div className="branch-table-actions"><button className="branch-action-button" onClick={() => edit(branch)}>Edit</button><button className="branch-delete-button" onClick={() => remove(branch.id)}>Delete</button></div></td></tr>)}</tbody>
        </table></div>
        {!filtered.length && <p className="branch-empty-message">No branches found.</p>}
      </section>
    </main>
  )
}

export default BranchesPage
