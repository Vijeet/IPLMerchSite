import { useParams } from 'react-router-dom';
import { useProduct } from '../hooks/useProducts';
import { useCart } from '../hooks/useCart';
import LoadingSpinner from '../components/LoadingSpinner';
import ErrorMessage from '../components/ErrorMessage';

const ProductDetailsPage = () => {
  const { id } = useParams<{ id: string }>();
  const { data: product, isLoading, isError, error } = useProduct(id ?? '');
  const { addItem } = useCart();

  if (isLoading) return <LoadingSpinner />;
  if (isError && error instanceof Error) return <ErrorMessage message={error.message} />;
  if (!product) return <ErrorMessage message="Product not found" />;

  return (
    <div className="product-details container">
      <img src={product.imageUrl} alt={product.name} />
      <h2>{product.name}</h2>
      <p>{product.description}</p>
      <p>Price: {product.price}</p>
      <p>Inventory: {product.inventoryCount}</p>
      <button onClick={() => addItem.mutate({ productId: product.id, quantity: 1 })}>
        Add to Cart
      </button>
    </div>
  );
};

export default ProductDetailsPage;
