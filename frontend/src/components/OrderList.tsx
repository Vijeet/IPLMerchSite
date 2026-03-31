import { Order } from '../types/types';

interface OrderListProps {
  orders: Order[];
}

const OrderList = ({ orders }: OrderListProps) => (
  <div>
    {orders.length === 0 ? (
      <p>No orders yet</p>
    ) : (
      orders.map(order => (
        <div key={order.orderId} className="order-card">
          <h3>Order {order.orderId}</h3>
          <p>Date: {new Date(order.createdAtUtc).toLocaleString()}</p>
          <p>Status: {order.status}</p>
          <p>Total: {order.total}</p>
          <ul>
            {order.items.map(item => (
              <li key={item.productId}>
                {item.productName} x {item.quantity} = {item.total}
              </li>
            ))}
          </ul>
        </div>
      ))
    )}
  </div>
);

export default OrderList;
