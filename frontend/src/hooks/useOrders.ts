import { useQuery } from '@tanstack/react-query';
import { api } from '../api/apiClient';
import { Order } from '../types/types';

const demoUserId = '11111111-1111-1111-1111-111111111111';

export const useOrders = () => {
  return useQuery<Order[]>(['orders', demoUserId], async () => {
    const response = await api.get<Order[]>(`/orders/${demoUserId}`);
    return response.data;
  });
};
