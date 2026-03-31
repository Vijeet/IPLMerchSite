import { Link } from 'react-router-dom';

const Header = () => (
  <header className="header">
    <div className="container">
      <h1>IPL Merch Store</h1>
      <nav>
        <Link to="/">Products</Link>
        <Link to="/cart">Cart</Link>
        <Link to="/orders">Orders</Link>
      </nav>
    </div>
  </header>
);

export default Header;
