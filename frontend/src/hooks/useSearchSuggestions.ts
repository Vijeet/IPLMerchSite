import { useQuery } from '@tanstack/react-query';
import { api } from '../api/apiClient';

export const useSearchSuggestions = (query: string) => {
  return useQuery(['searchSuggestions', query], async () => {
    if (!query) return [] as string[];
    const response = await api.get<string[]>('/search/suggestions', { params: { q: query } });
    return response.data;
  }, { enabled: !!query });
};
