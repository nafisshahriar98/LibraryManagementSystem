import { useState } from 'react'
import './BranchesPage.css'

const initialBranches = [
    {
        id: 1,
        name: 'Central Library',
        code: 'BR-001',
        address: '12 Main Street, Dhaka',
        phone: '01700000001',
        status: 'Active',
    },
    {
        id: 2,
        name: 'North Branch',
        code: 'BR-002',
        address: '25 North Avenue, Dhaka',
        phone: '01700000002',
        status: 'Active',
    },
    {
        id: 3,
        name: 'South Branch',
        code: 'BR-003',
        address: '8 Lake Road, Dhaka',
        phone: '01700000003',
        status: 'Inactive',
    },
]

function BranchesPage() {
    const [branches, setBranches] = useState(initialBranches)
    const [searchText, setSearchText] = useState('')
    const [showForm, setShowForm] = useState(false)
    const [editingBranchId, setEditingBranchId] = useState(null)

    const [name, setName] = useState('')
    const [code, setCode] = useState('')
    const [address, setAddress] = useState('')
    const [phone, setPhone] = useState('')
    const [status, setStatus] = useState('Active')
    const [error, setError] = useState('')

    function handleSaveBranch(event) {
        event.preventDefault()
        setError('')

        if (
            name === '' ||
            code === '' ||
            address === '' ||
            phone === ''
        ) {
            setError('Please complete all fields.')
            return
        }

        const codeAlreadyExists = branches.some(
            (branch) =>
                branch.code.toLowerCase() === code.toLowerCase() &&
                branch.id !== editingBranchId
        )

        if (codeAlreadyExists) {
            setError('A branch with this code already exists.')
            return
        }

        if (editingBranchId !== null) {
            const updatedBranches = branches.map((branch) => {
                if (branch.id === editingBranchId) {
                    return {
                        ...branch,
                        name: name,
                        code: code,
                        address: address,
                        phone: phone,
                        status: status,
                    }
                }

                return branch
            })

            setBranches(updatedBranches)
        } else {
            const newBranch = {
                id: Date.now(),
                name: name,
                code: code,
                address: address,
                phone: phone,
                status: status,
            }

            setBranches([...branches, newBranch])
        }

        resetBranchForm()
    }
    function resetBranchForm() {
        setName('')
        setCode('')
        setAddress('')
        setPhone('')
        setStatus('Active')
        setEditingBranchId(null)
        setError('')
        setShowForm(false)
    }

    function handleShowAddForm() {
        resetBranchForm()
        setShowForm(true)
    }

    function handleEditBranch(branch) {
        setName(branch.name)
        setCode(branch.code)
        setAddress(branch.address)
        setPhone(branch.phone)
        setStatus(branch.status)

        setEditingBranchId(branch.id)
        setError('')
        setShowForm(true)

        window.scrollTo({
            top: 0,
            behavior: 'smooth',
        })
    }

    function handleDeleteBranch(branchId) {
        const confirmed = window.confirm(
            'Are you sure you want to delete this branch?'
        )

        if (!confirmed) {
            return
        }

        const remainingBranches = branches.filter(
            (branch) => branch.id !== branchId
        )

        setBranches(remainingBranches)

        if (editingBranchId === branchId) {
            resetBranchForm()
        }
    }

    function handleCancel() {
        resetBranchForm()
    }

    const filteredBranches = branches.filter((branch) => {
        const search = searchText.toLowerCase()

        return (
            branch.name.toLowerCase().includes(search) ||
            branch.code.toLowerCase().includes(search) ||
            branch.address.toLowerCase().includes(search)
        )
    })

    return (
        <main>
            <header className="branches-header">
                <div>
                    <h1>Branch Management</h1>
                    <p>View and manage your library branches.</p>
                </div>

                <button
                    className="branch-primary-button"
                    type="button"
                    onClick={handleShowAddForm}
                >
                    Add Branch
                </button>
            </header>

            {showForm && (
                <section className="branch-form-card">
                    <div className="branch-form-heading">
                        <h2>
                            {editingBranchId !== null
                                ? 'Edit Branch'
                                : 'Add New Branch'}
                        </h2>
                        <p>
                            {editingBranchId !== null
                                ? 'Update the information for this branch.'
                                : 'Enter the information for the new branch.'}
                        </p>
                    </div>

                    <form onSubmit={handleSaveBranch}>
                        {error && (
                            <div className="branch-form-error" role="alert">
                                {error}
                            </div>
                        )}

                        <div className="branch-form-grid">
                            <div className="form-group">
                                <label htmlFor="branch-name">Branch name</label>

                                <input
                                    id="branch-name"
                                    type="text"
                                    placeholder="Enter branch name"
                                    value={name}
                                    onChange={(event) => setName(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="branch-code">Branch code</label>

                                <input
                                    id="branch-code"
                                    type="text"
                                    placeholder="For example, BR-004"
                                    value={code}
                                    onChange={(event) => setCode(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="branch-address">Address</label>

                                <input
                                    id="branch-address"
                                    type="text"
                                    placeholder="Enter branch address"
                                    value={address}
                                    onChange={(event) => setAddress(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="branch-phone">Phone</label>

                                <input
                                    id="branch-phone"
                                    type="tel"
                                    placeholder="Enter phone number"
                                    value={phone}
                                    onChange={(event) => setPhone(event.target.value)}
                                />
                            </div>

                            <div className="form-group">
                                <label htmlFor="branch-status">Status</label>

                                <select
                                    id="branch-status"
                                    value={status}
                                    onChange={(event) => setStatus(event.target.value)}
                                >
                                    <option value="Active">Active</option>
                                    <option value="Inactive">Inactive</option>
                                </select>
                            </div>
                        </div>

                        <div className="branch-form-actions">
                            <button
                                className="branch-secondary-button"
                                type="button"
                                onClick={handleCancel}
                            >
                                Cancel
                            </button>

                            <button
                                className="branch-primary-button"
                                type="submit"
                            >
                                {editingBranchId !== null
                                    ? 'Update Branch'
                                    : 'Save Branch'}
                            </button>
                        </div>
                    </form>
                </section>
            )}

            <section className="branches-card">
                <div className="branches-toolbar">
                    <input
                        className="branch-search"
                        type="search"
                        placeholder="Search by name, code, or address"
                        value={searchText}
                        onChange={(event) => setSearchText(event.target.value)}
                    />

                    <p>{filteredBranches.length} branch(es) found</p>
                </div>

                <div className="branches-table-container">
                    <table className="branches-table">
                        <thead>
                            <tr>
                                <th>Branch</th>
                                <th>Code</th>
                                <th>Address</th>
                                <th>Phone</th>
                                <th>Status</th>
                                <th>Actions</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filteredBranches.map((branch) => (
                                <tr key={branch.id}>
                                    <td>{branch.name}</td>
                                    <td>{branch.code}</td>
                                    <td>{branch.address}</td>
                                    <td>{branch.phone}</td>

                                    <td>
                                        <span
                                            className={`branch-status ${branch.status.toLowerCase()}`}
                                        >
                                            {branch.status}
                                        </span>
                                    </td>

                                    <td>
                                        <div className="branch-table-actions">
                                            <button
                                                className="branch-action-button"
                                                type="button"
                                                onClick={() => handleEditBranch(branch)}
                                            >
                                                Edit
                                            </button>

                                            <button
                                                className="branch-delete-button"
                                                type="button"
                                                onClick={() => handleDeleteBranch(branch.id)}
                                            >
                                                Delete
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    {filteredBranches.length === 0 && (
                        <p className="branch-empty-message">
                            No branches match your search.
                        </p>
                    )}
                </div>
            </section>
        </main>
    )
}

export default BranchesPage