interface SearchBarProps {
  value: string;
  onChange: (q: string) => void;
}

const SearchBar = ({ value, onChange }: SearchBarProps) => (
  <input
    className="input"
    value={value}
    onChange={event => onChange(event.target.value)}
    placeholder="Search product name or description"
  />
);

export default SearchBar;
