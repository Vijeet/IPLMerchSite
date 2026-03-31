import { Franchise } from '../types/types';

interface FranchiseFilterProps {
  franchises: Franchise[];
  value?: string;
  onChange: (value: string) => void;
}

const FranchiseFilter = ({ franchises, value = '', onChange }: FranchiseFilterProps) => (
  <select value={value} onChange={(e) => onChange(e.target.value)}>
    <option value="">All Franchises</option>
    {franchises.map(f => (
      <option key={f.id} value={f.id}>{f.name}</option>
    ))}
  </select>
);

export default FranchiseFilter;
