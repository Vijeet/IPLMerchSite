import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from '../api/apiClient';
import { Cart } from '../types/types';

const demoUserId = '11111111-1111-1111-1111-111111111111';

export const useCart = () => {
  const queryClient = useQueryClient();
  const cartQuery = useQuery<Cart>(['cart', demoUserId], async () => {
    const response = await api.get<Cart>(`/cart/${demoUserId}`);
    return response.data;
  });

  const addItem = useMutation(
    async (payload: { productId: string; quantity: number }) => {
      const response = await api.post<Cart>(`/cart/${demoUserId}/items`, payload);
      return response.data;
    },
    {
      onSuccess: (data) => queryClient.setQueryData(['cart', demoUserId], data)
    }
  );

  const updateItem = useMutation(
    async (payload: { productId: string; quantity: number }) => {
      const response = await api.put<Cart>(`/cart/${demoUserId}/items/${payload.productId}`, payload);
      return response.data;
    },
    {
      onSuccess: (data) => queryClient.setQueryData(['cart', demoUserId], data)
    }
  );

  const removeItem = useMutation(
    async (productId: string) => {
      await api.delete(`/cart/${demoUserId}/items/${productId}`);
    },
    {
      onSuccess: () => queryClient.invalidateQueries(['cart', demoUserId])
    }
  );

  const checkout = useMutation(
    async () => {
      const response = await api.post('/orders/checkout', { userId: demoUserId });
      return response.data;
    },
    {
      onSuccess: () => {
        queryClient.invalidateQueries(['cart', demoUserId]);
        queryClient.invalidateQueries(['orders', demoUserId]);
      }
    }
  );

  return { cartQuery, addItem, updateItem, removeItem, checkout, userId: demoUserId };
};
