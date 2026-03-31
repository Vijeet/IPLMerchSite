import { useCart } from '../hooks/useCart';
import CartSummary from '../components/CartSummary';
import LoadingSpinner from '../components/LoadingSpinner';
import ErrorMessage from '../components/ErrorMessage';

const CartPage = () => {
  const { cartQuery, updateItem, removeItem, checkout } = useCart();

  if (cartQuery.isLoading) return <LoadingSpinner />;
  if (cartQuery.isError && cartQuery.error instanceof Error) return <ErrorMessage message={cartQuery.error.message} />;

  const cart = cartQuery.data;
  if (!cart) return <p>Cart is empty</p>;

  return (
    <div className="container">
      <h2>Your Cart</h2>
      <CartSummary
        items={cart.items}
        total={cart.total}
        onUpdate={(productId, q) => updateItem.mutate({ productId, quantity: q })}
        onRemove={(productId) => removeItem.mutate(productId)}
        onCheckout={() => checkout.mutate()}
      />
      {checkout.isError && checkout.error instanceof Error && <ErrorMessage message={checkout.error.message} />}
      {checkout.isSuccess && <p>Checkout complete, order placed!</p>}
    </div>
  );
};

export default CartPage;
