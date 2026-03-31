import { useQuery } from '@tanstack/react-query';
import { api } from '../api/apiClient';
import { Franchise } from '../types/types';

export const useFranchises = () => {
  return useQuery<Franchise[]>(['franchises'], async () => {
    const response = await api.get('/franchises');
    return response.data;
  });
};
