import { Product } from '../types/types';
import { Link } from 'react-router-dom';

interface ProductCardProps { 
  product: Product; 
  onAddToCart?: (productId: string) => void; 
}

const ProductCard = ({ product, onAddToCart }: ProductCardProps) => (
  <div className="card">
    <img src={product.imageUrl} alt={product.name} />
    <div className="card-body">
      <h3>{product.name}</h3>
      <p>{product.description}</p>
      <p>{product.price} {product.currency}</p>
      <div className="card-actions">
        <Link to={`/products/${product.id}`} className="btn">
          Details
        </Link>
        {onAddToCart && (
          <button className="btn" onClick={() => onAddToCart(product.id)}>
            Add to Cart
          </button>
        )}
      </div>
    </div>
  </div>
);

export default ProductCard;
