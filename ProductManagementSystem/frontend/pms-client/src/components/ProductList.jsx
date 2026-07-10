import React, { useEffect, useState, useCallback } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import Header from './Header';
import { productService } from '../services/productService';

export default function ProductList() {
  const [products, setProducts] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize] = useState(10);
  const [nameFilter, setNameFilter] = useState('');
  const [minPrice, setMinPrice] = useState('');
  const [maxPrice, setMaxPrice] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const navigate = useNavigate();

  const loadProducts = useCallback(async (pageArg = 1) => {
    setLoading(true);
    setError('');
    try {
      const result = await productService.search({
        name: nameFilter,
        minPrice,
        maxPrice,
        page: pageArg,
        pageSize
      });
      setProducts(result.items);
      setTotalCount(result.totalCount);
      setPage(result.page);
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to load products.');
    } finally {
      setLoading(false);
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [nameFilter, minPrice, maxPrice, pageSize]);

  useEffect(() => {
    loadProducts(1);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  const handleSearch = (e) => {
    e.preventDefault();
    loadProducts(1);
  };

  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));

  return (
    <div className="page-wide">
      <Header title="Products" />

      <div className="toolbar">
        <form className="search-form" onSubmit={handleSearch}>
          <input
            className="text-input search-input"
            placeholder="Search by name..."
            value={nameFilter}
            onChange={(e) => setNameFilter(e.target.value)}
          />
          <input
            className="text-input search-input-small"
            placeholder="Min price"
            type="number"
            step="0.01"
            value={minPrice}
            onChange={(e) => setMinPrice(e.target.value)}
          />
          <input
            className="text-input search-input-small"
            placeholder="Max price"
            type="number"
            step="0.01"
            value={maxPrice}
            onChange={(e) => setMaxPrice(e.target.value)}
          />
          <button className="btn btn-primary" type="submit">Search</button>
        </form>
        <button className="btn btn-primary" onClick={() => navigate('/products/add')}>
          Add Product
        </button>
      </div>

      {error && <div className="error-text">{error}</div>}

      <div className="table-wrapper">
        <table className="data-table">
          <thead>
            <tr>
              <th>Name</th>
              <th>Description</th>
              <th>Price</th>
              <th>Created</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {loading && (
              <tr><td colSpan={5} className="empty-row">Loading...</td></tr>
            )}
            {!loading && products.length === 0 && (
              <tr><td colSpan={5} className="empty-row">No products found.</td></tr>
            )}
            {!loading && products.map((p) => (
              <tr key={p.id}>
                <td>{p.name}</td>
                <td>{p.description}</td>
                <td>{p.price.toLocaleString(undefined, { minimumFractionDigits: 2 })}</td>
                <td>{new Date(p.createdAt).toLocaleDateString()}</td>
                <td className="actions-cell">
                  <Link className="btn btn-small" to={`/products/edit/${p.id}`}>Edit</Link>
                  <Link className="btn btn-small btn-danger" to={`/products/delete/${p.id}`}>Delete</Link>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <div className="pagination">
        <button
          className="btn btn-outline"
          disabled={page <= 1}
          onClick={() => loadProducts(page - 1)}
        >
          Previous
        </button>
        <span>Page {page} of {totalPages}</span>
        <button
          className="btn btn-outline"
          disabled={page >= totalPages}
          onClick={() => loadProducts(page + 1)}
        >
          Next
        </button>
      </div>
    </div>
  );
}
