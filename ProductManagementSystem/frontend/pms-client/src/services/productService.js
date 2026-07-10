import api from './api';

export const productService = {
  async getAll() {
    const response = await api.get('/products');
    return response.data.data;
  },

  async getById(id) {
    const response = await api.get(`/products/${id}`);
    return response.data.data;
  },

  async search({ name, minPrice, maxPrice, page = 1, pageSize = 20 }) {
    const params = {};
    if (name) params.name = name;
    if (minPrice !== '' && minPrice !== undefined && minPrice !== null) params.minPrice = minPrice;
    if (maxPrice !== '' && maxPrice !== undefined && maxPrice !== null) params.maxPrice = maxPrice;
    params.page = page;
    params.pageSize = pageSize;

    const response = await api.get('/products/search', { params });
    return response.data.data;
  },

  async create(product) {
    const response = await api.post('/products', product);
    return response.data.data;
  },

  async update(id, product) {
    const response = await api.put(`/products/${id}`, product);
    return response.data.data;
  },

  async remove(id) {
    const response = await api.delete(`/products/${id}`);
    return response.data;
  }
};
