import { useCallback, useEffect, useState } from 'react'
import { apiRequest } from '../api/apiClient'
import { useAuth } from '../auth/AuthContext'
import './MembersPage.css'

const emptyForm = { memberNumber: '', fullName: '', email: '', phone: '' }

function MembersPage() {
  const { user } = useAuth()
  const [members, setMembers] = useState([])
  const [search, setSearch] = useState('')
  const [form, setForm] = useState(emptyForm)
  const [editingId, setEditingId] = useState(null)
  const [showForm, setShowForm] = useState(false)
  const [error, setError] = useState('')
  const load = useCallback(async () => { try { setMembers(await apiRequest('/members')) } catch (requestError) { setError(requestError.message) } }, [])
  useEffect(() => { load() }, [load])
  function change(event) { setForm({ ...form, [event.target.name]: event.target.value }) }
  function close() { setForm(emptyForm); setEditingId(null); setShowForm(false); setError('') }
  async function submit(event) {
    event.preventDefault()
    try {
      const body = editingId ? { fullName: form.fullName, email: form.email, phone: form.phone } : form
      await apiRequest(editingId ? `/members/${editingId}` : '/members', { method: editingId ? 'PUT' : 'POST', body: JSON.stringify(body) })
      close(); await load()
    } catch (requestError) { setError(requestError.message) }
  }
  function edit(member) { setForm({ memberNumber: member.memberNumber, fullName: member.fullName, email: member.email, phone: member.phone }); setEditingId(member.id); setShowForm(true) }
  async function toggle(member) { try { await apiRequest(`/members/${member.id}/status`, { method: 'PATCH', body: JSON.stringify({ isActive: !member.isActive }) }); await load() } catch (requestError) { setError(requestError.message) } }
  async function remove(id) { if (!window.confirm('Delete this member?')) return; try { await apiRequest(`/members/${id}`, { method: 'DELETE' }); await load() } catch (requestError) { setError(requestError.message) } }
  const filtered = members.filter((member) => `${member.fullName} ${member.memberNumber} ${member.email}`.toLowerCase().includes(search.toLowerCase()))
  return <main><header className="members-header"><div><h1>Members</h1><p>Manage library memberships.</p></div><button className="member-primary-button" onClick={() => setShowForm(true)}>Add Member</button></header>
    {showForm && <section className="member-form-card"><div className="member-form-heading"><h2>{editingId ? 'Edit Member' : 'Add Member'}</h2></div><form onSubmit={submit}>{error && <div className="member-form-error">{error}</div>}<div className="member-form-grid">{['memberNumber', 'fullName', 'email', 'phone'].map((field) => <div className="form-group" key={field}><label htmlFor={`member-${field}`}>{field.replace(/([A-Z])/g, ' $1')}</label><input id={`member-${field}`} name={field} type={field === 'email' ? 'email' : 'text'} value={form[field]} onChange={change} disabled={editingId && field === 'memberNumber'} required /></div>)}</div><div className="member-form-actions"><button className="member-secondary-button" type="button" onClick={close}>Cancel</button><button className="member-primary-button" type="submit">Save</button></div></form></section>}
    {error && !showForm && <p role="alert">{error}</p>}<section className="members-card"><div className="members-toolbar"><input className="member-search" placeholder="Search members" value={search} onChange={(event) => setSearch(event.target.value)} /><p>{filtered.length} member(s)</p></div><div className="members-table-container"><table className="members-table"><thead><tr><th>Number</th><th>Name</th><th>Email</th><th>Phone</th><th>Status</th><th>Actions</th></tr></thead><tbody>{filtered.map((member) => <tr key={member.id}><td>{member.memberNumber}</td><td>{member.fullName}</td><td>{member.email}</td><td>{member.phone}</td><td>{member.isActive ? 'Active' : 'Inactive'}</td><td><div className="member-table-actions"><button className="member-action-button" onClick={() => edit(member)}>Edit</button><button className="member-action-button" onClick={() => toggle(member)}>{member.isActive ? 'Deactivate' : 'Activate'}</button>{user.role === 'Admin' && <button className="member-delete-button" onClick={() => remove(member.id)}>Delete</button>}</div></td></tr>)}</tbody></table></div>{!filtered.length && <p className="member-empty-message">No members found.</p>}</section>
  </main>
}

export default MembersPage
