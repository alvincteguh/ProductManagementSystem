import React from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export default function Header({ title }) {
  const { logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <div className="app-header">
      <div>
        <div className="app-title">Product Management System</div>
        {title && <div className="app-subtitle">{title}</div>}
      </div>
      <button className="btn btn-outline" onClick={handleLogout}>Logout</button>
    </div>
  );
}
