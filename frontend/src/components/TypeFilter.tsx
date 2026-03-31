import { ProductType } from '../types/types';

interface TypeFilterProps {
  value?: string;
  onChange: (value: string) => void;
}

const types: ProductType[] = ['Jersey','Cap','Flag','AutographedPhoto','Mug','Hoodie','Keychain'];

const TypeFilter = ({ value = '', onChange }: TypeFilterProps) => (
  <select value={value} onChange={(e) => onChange(e.target.value)}>
    <option value="">All Types</option>
    {types.map(type => <option key={type} value={type}>{type}</option>)}
  </select>
);

export default TypeFilter;
