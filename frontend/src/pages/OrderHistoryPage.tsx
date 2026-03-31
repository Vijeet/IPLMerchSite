import { useOrders } from '../hooks/useOrders';
import OrderList from '../components/OrderList';
import LoadingSpinner from '../components/LoadingSpinner';
import ErrorMessage from '../components/ErrorMessage';

const OrderHistoryPage = () => {
  const { data, isLoading, isError, error } = useOrders();

  if (isLoading) return <LoadingSpinner />;
  if (isError && error instanceof Error) return <ErrorMessage message={error.message} />;

  return (
    <div className="container">
      <h2>Order History</h2>
      <OrderList orders={data || []} />
    </div>
  );
};

export default OrderHistoryPage;
