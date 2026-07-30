import { useState } from 'react'
import './MembersPage.css'

const initialMembers = [
    {
        id: 1,
        memberNumber: 'MEM-001',
        fullName: 'Ayesha Rahman',
        email: 'ayesha@example.com',
        phone: '01710000001',
        status: 'Active',
    },
    {
        id: 2,
        memberNumber: 'MEM-002',
        fullName: 'Tanvir Hasan',
        email: 'tanvir@example.com',
        phone: '01710000002',
        status: 'Active',
    },
    {
        id: 3,
        memberNumber: 'MEM-003',
        fullName: 'Nusrat Jahan',
        email: 'nusrat@example.com',
        phone: '01710000003',
        status: 'Inactive',
    },
]

function MembersPage() {
    const [members, setMembers] = useState(initialMembers)
    const [searchText, setSearchText] = useState('')
    const [showForm, setShowForm] = useState(false)
    const [editingMemberId, setEditingMemberId] = useState(null)

    const [memberNumber, setMemberNumber] = useState('')
    const [fullName, setFullName] = useState('')
    const [email, setEmail] = useState('')
    const [phone, setPhone] = useState('')
    const [status, setStatus] = useState('Active')
    const [error, setError] = useState('')

    function handleSaveMember(event) {
        event.preventDefault()
        setError('')

        if (
            memberNumber === '' ||
            fullName === '' ||
            email === '' ||
            phone === ''
        ) {
            setError('Please complete all fields.')
            return
        }

        const memberNumberExists = members.some(
            (member) =>
                member.memberNumber.toLowerCase() ===
                memberNumber.toLowerCase() &&
                member.id !== editingMemberId
        )

        if (memberNumberExists) {
            setError('This member number already exists.')
            return
        }

        const emailExists = members.some(
            (member) =>
                member.email.toLowerCase() === email.toLowerCase() &&
                member.id !== editingMemberId
        )

        if (emailExists) {
            setError('A member with this email already exists.')
            return
        }

        if (editingMemberId !== null) {
            const updatedMembers = members.map((member) => {
                if (member.id === editingMemberId) {
                    return {
                        ...member,
                        memberNumber: memberNumber,
                        fullName: fullName,
                        email: email,
                        phone: phone,
                        status: status,
                    }
                }

                return member
            })

            setMembers(updatedMembers)
        } else {
            const newMember = {
                id: Date.now(),
                memberNumber: memberNumber,
                fullName: fullName,
                email: email,
                phone: phone,
                status: status,
            }

            setMembers([...members, newMember])
        }

        resetMemberForm()
    }

    function resetMemberForm() {
        setMemberNumber('')
        setFullName('')
        setEmail('')
        setPhone('')
        setStatus('Active')
        setEditingMemberId(null)
        setError('')
        setShowForm(false)
    }

    function handleShowAddForm() {
        resetMemberForm()
        setShowForm(true)
    }

    function handleEditMember(member) {
        setMemberNumber(member.memberNumber)
        setFullName(member.fullName)
        setEmail(member.email)
        setPhone(member.phone)
        setStatus(member.status)

        setEditingMemberId(member.id)
        setError('')
        setShowForm(true)

        window.scrollTo({
            top: 0,
            behavior: 'smooth',
        })
    }

    function handleDeleteMember(memberId) {
        const confirmed = window.confirm(
            'Are you sure you want to delete this member?'
        )

        if (!confirmed) {
            return
        }

        const remainingMembers = members.filter(
            (member) => member.id !== memberId
        )

        setMembers(remainingMembers)

        if (editingMemberId === memberId) {
            resetMemberForm()
        }
    }

    const filteredMembers = members.filter((member) => {
        const search = searchText.toLowerCase()

        return (
            member.fullName.toLowerCase().includes(search) ||
            member.memberNumber.toLowerCase().includes(search) ||
            member.email.toLowerCase().includes(search) ||
            member.phone.includes(search)
        )
    })

    return (
        <main>
            <header className="members-header">
                <div>
                    <h1>Member Management</h1>
                    <p>View and manage registered library members.</p>
                </div>

                <button
                    className="member-primary-button"
                    type="button"
                    onClick={handleShowAddForm}
                >
                    Add Member
                </button>
            </header>

            {showForm && (
                <section className="member-form-card">
                    <div className="member-form-heading">
                        <h2>
                            {editingMemberId !== null
                                ? 'Edit Member'
                                : 'Add New Member'}
                        </h2>

                        <p>
                            {editingMemberId !== null
                                ? 'Update this member information.'
                                : 'Enter the information for the new member.'}
                        </p>
                    </div>

                    <form onSubmit={handleSaveMember}>
                        {error && (
                            <div className="member-form-error" role="alert">
                                {error}
                            </div>
                        )}

                        <div className="member-form-grid">
                            <div className="form-group">
                                <label htmlFor="member-number">Member number</label>

                                <input
                                    id="member-number"
                                    type="text"
                                    placeholder="For example, MEM-004"
                                    value={memberNumber}
                                    onChange={(event) =>
                                        setMemberNumber(event.target.value)
                                    }
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="member-name">Full name</label>

                                <input
                                    id="member-name"
                                    type="text"
                                    placeholder="Enter full name"
                                    value={fullName}
                                    onChange={(event) => setFullName(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="member-email">Email</label>

                                <input
                                    id="member-email"
                                    type="email"
                                    placeholder="Enter email address"
                                    value={email}
                                    onChange={(event) => setEmail(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="member-phone">Phone</label>

                                <input
                                    id="member-phone"
                                    type="tel"
                                    placeholder="Enter phone number"
                                    value={phone}
                                    onChange={(event) => setPhone(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="member-status">Status</label>

                                <select
                                    id="member-status"
                                    value={status}
                                    onChange={(event) => setStatus(event.target.value)}
                                >
                                    <option value="Active">Active</option>
                                    <option value="Inactive">Inactive</option>
                                </select>
                            </div>
                        </div>

                        <div className="member-form-actions">
                            <button
                                className="member-secondary-button"
                                type="button"
                                onClick={resetMemberForm}
                            >
                                Cancel
                            </button>

                            <button
                                className="member-primary-button"
                                type="submit"
                            >
                                {editingMemberId !== null
                                    ? 'Update Member'
                                    : 'Save Member'}
                            </button>
                        </div>
                    </form>
                </section>
            )}

            <section className="members-card">
                <div className="members-toolbar">
                    <input
                        className="member-search"
                        type="search"
                        placeholder="Search by name, member number, email, or phone"
                        value={searchText}
                        onChange={(event) => setSearchText(event.target.value)}
                    />

                    <p>{filteredMembers.length} member(s) found</p>
                </div>

                <div className="members-table-container">
                    <table className="members-table">
                        <thead>
                            <tr>
                                <th>Member Number</th>
                                <th>Full Name</th>
                                <th>Email</th>
                                <th>Phone</th>
                                <th>Status</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredMembers.map((member) => (
                                <tr key={member.id}>
                                    <td>{member.memberNumber}</td>
                                    <td>{member.fullName}</td>
                                    <td>{member.email}</td>
                                    <td>{member.phone}</td>

                                    <td>
                                        <span
                                            className={`member-status ${member.status.toLowerCase()}`}
                                        >
                                            {member.status}
                                        </span>
                                    </td>

                                    <td>
                                        <div className="member-table-actions">
                                            <button
                                                className="member-action-button"
                                                type="button"
                                                onClick={() => handleEditMember(member)}
                                            >
                                                Edit
                                            </button>

                                            <button
                                                className="member-delete-button"
                                                type="button"
                                                onClick={() => handleDeleteMember(member.id)}
                                            >
                                                Delete
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    {filteredMembers.length === 0 && (
                        <p className="member-empty-message">
                            No members match your search.
                        </p>
                    )}
                </div>
            </section>
        </main>
    )
}

export default MembersPage