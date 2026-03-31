import { useQuery } from '@tanstack/react-query';
import { api } from '../api/apiClient';
import { Product } from '../types/types';

interface SearchResult {
  products: Product[];
  total: number;
  page: number;
  pageSize: number;
}

export const useProducts = (page: number, pageSize: number, query?: string, franchiseId?: string, type?: string) => {
  return useQuery(['products', page, pageSize, query, franchiseId, type], async () => {
    const params: Record<string, any> = { page, pageSize };
    if (query) params.q = query;
    if (franchiseId) params.franchiseId = franchiseId;
    if (type) params.type = type;
    const response = await api.get<SearchResult>('/products/search', { params });
    return response.data;
  });
};

export const useProduct = (id: string) => {
  return useQuery<Product>(['product', id], async () => {
    const response = await api.get<Product>(`/products/${id}`);
    return response.data;
  });
};
