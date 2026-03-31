import { CartItem } from '../types/types';

interface props { 
  items: CartItem[]; 
  onUpdate: (id: string, q: number) => void; 
  onRemove: (id: string) => void; 
  onCheckout: () => void; 
  total: number; 
}

const CartSummary = ({ items, onUpdate, onRemove, onCheckout, total }: props) => (
  <div className="cart-summary">
    <h2>Cart Summary</h2>
    {items.length === 0 ? (
      <p>Cart is empty</p>
    ) : (
      <>
        <ul>
          {items.map(i => (
            <li key={i.productId}>
              <strong>{i.productName}</strong> x {i.quantity} @ {i.unitPrice} = {i.totalAmount}
              <div>
                <button onClick={() => onUpdate(i.productId, Math.max(0, i.quantity - 1))}>-</button>
                <button onClick={() => onUpdate(i.productId, i.quantity + 1)}>+</button>
                <button onClick={() => onRemove(i.productId)}>Remove</button>
              </div>
            </li>
          ))}
        </ul>
        <p>Total: {total}</p>
        <button onClick={onCheckout}>Checkout</button>
      </>
    )}
  </div>
);

export default CartSummary;
