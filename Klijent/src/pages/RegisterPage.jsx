import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { register as registerService } from '../services/authService';
import './Auth.css';

const RegisterPage = () => {
  const [displayName, setDisplayName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState(false);
  const [isLoading, setIsLoading] = useState(false);

  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess(false);
    setIsLoading(true);

    try {
      await registerService({ email, password, displayName });

      setSuccess(true);
      setTimeout(() => {
        navigate('/login');
      }, 2000);

    } catch (err) {
      setError(err.message || "Neuspešna registracija. Proverite podatke i lozinku.");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-card glass-panel">
        <h2 className="auth-title">Kreiraj Nalog</h2>
        <p className="auth-subtitle">Pridruži se svetu ekskluzivnih parfema.</p>

        {error && <div className="auth-error">{error}</div>}
        {success && (
          <div style={{ background: 'rgba(40, 167, 69, 0.1)', color: '#28a745', padding: '10px', borderRadius: '6px', marginBottom: '20px', border: '1px solid rgba(40, 167, 69, 0.3)' }}>
            Uspešna registracija! Preusmeravanje na prijavu...
          </div>
        )}

        <form onSubmit={handleSubmit} className="auth-form">
          <div className="input-group">
            <label>Korisničko Ime</label>
            <input
              type="text"
              value={displayName}
              onChange={(e) => setDisplayName(e.target.value)}
              required
              placeholder="username123"
            />
          </div>

          <div className="input-group">
            <label>Email</label>
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              required
              placeholder="email"
            />
          </div>

          <div className="input-group">
            <label>Lozinka</label>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              required
              placeholder="••••••••"
            />
            <small style={{ display: 'block', marginTop: '5px', color: '#aaa', fontSize: '0.8rem', textAlign: 'left' }}>
              Mora sadržati veliko slovo, malo slovo, broj i specijalni karakter.
            </small>
          </div>

          <button type="submit" className="auth-button" disabled={isLoading || success}>
            {isLoading ? 'Učitavanje...' : 'Registruj se'}
          </button>
        </form>

        <p style={{ marginTop: '20px', color: '#ccc', fontSize: '0.9rem' }}>
          Već imaš nalog? <Link to="/login" style={{ color: 'var(--accent-gold)', textDecoration: 'none' }}>Prijavi se ovde</Link>
        </p>
      </div>
    </div>
  );
};

export default RegisterPage;
