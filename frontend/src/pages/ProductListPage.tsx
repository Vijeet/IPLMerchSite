import { useState } from 'react';
import { useFranchises } from '../hooks/useFranchises';
import { useProducts } from '../hooks/useProducts';
import { useCart } from '../hooks/useCart';
import SearchBar from '../components/SearchBar';
import FranchiseFilter from '../components/FranchiseFilter';
import TypeFilter from '../components/TypeFilter';
import ProductCard from '../components/ProductCard';
import LoadingSpinner from '../components/LoadingSpinner';
import ErrorMessage from '../components/ErrorMessage';

const ProductListPage = () => {
  const [search, setSearch] = useState('');
  const [franchiseId, setFranchiseId] = useState('');
  const [type, setType] = useState('');
  const [page, setPage] = useState(1);
  const pageSize = 12;

  const { data: franchises, isLoading: fLoading } = useFranchises();
  const { data, isLoading, isError, error } = useProducts(page, pageSize, search, franchiseId, type);
  const { addItem } = useCart();

  if (fLoading || isLoading) return <LoadingSpinner />;
  if (isError && error instanceof Error) return <ErrorMessage message={error.message} />;

  return (
    <div className="product-page container">
      <div className="filters">
        <SearchBar value={search} onChange={setSearch} />
        {franchises && <FranchiseFilter franchises={franchises} value={franchiseId} onChange={v => { setFranchiseId(v); setPage(1); }} />}
        <TypeFilter value={type} onChange={v => { setType(v); setPage(1); }} />
      </div>

      <div className="product-grid">
        {data?.products.map((product) => (
          <ProductCard
            key={product.id}
            product={product}
            onAddToCart={(id) => addItem.mutate({ productId: id, quantity: 1 })}
          />
        ))}
      </div>

      <div className="pagination">
        <button disabled={page <= 1} onClick={() => setPage(p => Math.max(1, p - 1))}>Prev</button>
        <span>{page}</span>
        <button onClick={() => setPage(p => p + 1)}>Next</button>
      </div>
    </div>
  );
};

export default ProductListPage;
