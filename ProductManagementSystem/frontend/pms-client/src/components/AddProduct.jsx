import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import Header from './Header';
import { productService } from '../services/productService';

export default function AddProduct() {
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [price, setPrice] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);
    try {
      await productService.create({ name, description, price: parseFloat(price) });
      navigate('/products');
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to create product.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="page-center">
      <div className="panel">
        <Header title="Add Product" />

        <form onSubmit={handleSubmit}>
          <label className="field-label">Name</label>
          <input className="text-input" value={name} onChange={(e) => setName(e.target.value)} required />

          <label className="field-label">Description</label>
          <input className="text-input" value={description} onChange={(e) => setDescription(e.target.value)} required />

          <label className="field-label">Price</label>
          <input
            className="text-input"
            type="number"
            step="0.01"
            min="0.01"
            value={price}
            onChange={(e) => setPrice(e.target.value)}
            required
          />

          {error && <div className="error-text">{error}</div>}

          <div className="button-row">
            <button className="btn btn-primary" type="submit" disabled={loading}>
              {loading ? 'Saving...' : 'Save'}
            </button>
            <button className="btn btn-secondary" type="button" onClick={() => navigate('/products')}>
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
