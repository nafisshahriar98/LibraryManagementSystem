import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import './LoginPage.css'

function LoginPage() {
  const navigate = useNavigate()

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [rememberMe, setRememberMe] = useState(false)
  const [error, setError] = useState('')

  function handleSubmit(event) {
    event.preventDefault()
    setError('')

    if (email === '' || password === '') {
      setError('Email and password are required.')
      return
    }

    if (email !== 'admin@library.com' || password !== 'admin123') {
      setError('The email or password is incorrect.')
      return
    }

    navigate('/dashboard')
  }

  return (
    <main className="login-page">
      <section className="login-brand">
        <div className="brand-logo">LM</div>

        <h1>Library Management System</h1>

        <p>
          Manage books, members, branches, borrowing, and reservations
          from one secure platform.
        </p>
      </section>

      <section className="login-content">
        <div className="login-card">
          <h2>Welcome back</h2>

          <p className="login-subtitle">
            Enter your credentials to access your account.
          </p>

          <form onSubmit={handleSubmit}>
            {error && (
              <div className="login-error" role="alert">
                {error}
              </div>
            )}

            <div className="form-group">
              <label htmlFor="email">Email address</label>

              <input
                id="email"
                type="email"
                placeholder="name@example.com"
                value={email}
                onChange={(event) => setEmail(event.target.value)}
              />
            </div>

            <div className="form-group">
              <label htmlFor="password">Password</label>

              <input
                id="password"
                type="password"
                placeholder="Enter your password"
                value={password}
                onChange={(event) => setPassword(event.target.value)}
              />
            </div>

            <div className="login-options">
              <label className="remember-me">
                <input
                  type="checkbox"
                  checked={rememberMe}
                  onChange={(event) => setRememberMe(event.target.checked)}
                />
                Remember me
              </label>

              <a className="forgot-password" href="#">
                Forgot password?
              </a>
            </div>

            <button className="login-button" type="submit">
              Sign in
            </button>
          </form>

          <p className="demo-message">
            Demo: admin@library.com / admin123
          </p>
        </div>
      </section>
    </main>
  )
}

export default LoginPage