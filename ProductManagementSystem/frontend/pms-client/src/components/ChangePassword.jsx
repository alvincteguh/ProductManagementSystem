import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { authService } from '../services/authService';

export default function ChangePassword() {
  const { userId: currentUserId, isAuthenticated, logout } = useAuth();
  const [userId, setUserId] = useState(currentUserId || '');
  const [newPassword, setNewPassword] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    setLoading(true);
    try {
      await authService.changePassword(userId, newPassword);
      setSuccess('Password changed. Please log in again with your new password.');

      setTimeout(() => {
        if (isAuthenticated) logout();
        navigate('/login');
      }, 1500);
    } catch (err) {
      setError(err.response?.data?.message);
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
            required
          />

          <label className="field-label">New Password</label>
          <input
            className="text-input"
            type="password"
            value={newPassword}
            onChange={(e) => setNewPassword(e.target.value)}
            minLength={6}
            required
          />

          {error && <div className="error-text">{error}</div>}
          {success && <div className="success-text">{success}</div>}

          <button className="btn btn-primary btn-block" type="submit" disabled={loading}>
            {loading ? 'Submitting...' : 'Submit'}
          </button>

          <button
            className="btn btn-secondary btn-block"
            type="button"
            onClick={() => navigate('/login')}
          >
            Back to Login
          </button>
        </form>
      </div>
    </div>
  );
}
