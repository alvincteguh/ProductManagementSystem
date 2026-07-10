import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Register() {
  const [userId, setUserId] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const { register } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      await register(userId, password);
      navigate('/login');
    } catch (err) {
      setError(err.response?.data?.message || 'Registration failed.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="page-center">
      <div className="panel">
        <h2 className="panel-title">Product Management System</h2>

        <form onSubmit={handleSubmit}>
          <label className="field-label">User ID</label>
          <input
            className="text-input"
            type="text"
            value={userId}
            onChange={(e) => setUserId(e.target.value)}
            minLength={3}
            required
          />

          <label className="field-label">Password</label>
          <input
            className="text-input"
            type="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            minLength={6}
            required
          />

          {error && <div className="error-text">{error}</div>}

          <button className="btn btn-primary btn-block" type="submit" disabled={loading}>
            {loading ? 'Registering...' : 'Register'}
          </button>

          <Link className="btn btn-secondary btn-block" to="/login">Back to Login</Link>
        </form>
      </div>
    </div>
  );
}
