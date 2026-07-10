import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import Header from './Header';
import { productService } from '../services/productService';

export default function DeleteProduct() {
  const { id } = useParams();
  const [product, setProduct] = useState(null);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const [fetching, setFetching] = useState(true);
  const navigate = useNavigate();

  useEffect(() => {
    let mounted = true;
    productService.getById(id)
      .then((p) => { if (mounted) setProduct(p); })
      .catch((err) => setError(err.response?.data?.message || 'Failed to load product.'))
      .finally(() => setFetching(false));
    return () => { mounted = false; };
  }, [id]);

  const handleDelete = async () => {
    setError('');
    setLoading(true);
    try {
      await productService.remove(id);
      navigate('/products');
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to delete product.');
    } finally {
      setLoading(false);
    }
  };

  if (fetching) {
    return (
      <div className="page-center">
        <div className="panel"><Header title="Delete Product" /><p>Loading...</p></div>
      </div>
    );
  }

  return (
    <div className="page-center">
      <div className="panel">
        <Header title="Delete Product" />

        <form onSubmit={(e) => e.preventDefault()}>
          <label className="field-label">Name</label>
          <input className="text-input" value={product?.name || ''} readOnly />

          <label className="field-label">Description</label>
          <input className="text-input" value={product?.description || ''} readOnly />

          <label className="field-label">Price</label>
          <input className="text-input" value={product?.price ?? ''} readOnly />

          {error && <div className="error-text">{error}</div>}

          <div className="button-row">
            <button className="btn btn-danger" type="button" onClick={handleDelete} disabled={loading}>
              {loading ? 'Deleting...' : 'Save'}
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
