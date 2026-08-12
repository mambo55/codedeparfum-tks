import React, { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { login as loginService } from '../services/authService';
import { jwtDecode } from "jwt-decode";
import './Auth.css';

const LoginPage = () => {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);

  const auth = useAuth() || {};
  const login = auth.login || (() => console.log('Login failed: Context missing'));

  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      const response = await loginService(email, password);

      const token = response.token || response.Token || response;

      const decodedData = jwtDecode(token);

      const userObj = {
        id: decodedData["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] || decodedData.sub,
        email: decodedData["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] || decodedData.email,
        role: decodedData["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || decodedData.role,
        displayName: decodedData.displayName
      };

      login(userObj, token);
      navigate('/');

    } catch (err) {
      setError(err.message || "Neuspešno logovanje. Proverite kredencijale.");
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-card glass-panel">
        <h2 className="auth-title">Dobrodošli Nazad</h2>
        <p className="auth-subtitle">Unesite svoje podatke za pristup kolekciji.</p>

        {error && <div className="auth-error">{error}</div>}

        <form onSubmit={handleSubmit} className="auth-form">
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
          </div>

          <button type="submit" className="auth-button" disabled={isLoading}>
            {isLoading ? 'Učitavanje...' : 'Prijavi se'}
          </button>
        </form>

        <p style={{ marginTop: '20px', color: '#ccc', fontSize: '0.9rem', textAlign: 'center' }}>
          Nemate nalog? <Link to="/register" style={{ color: 'var(--accent-gold)', textDecoration: 'none' }}>Registrujte se ovde</Link>
        </p>
      </div>
    </div>
  );
};

export default LoginPage;