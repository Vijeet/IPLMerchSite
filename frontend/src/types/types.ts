export type ProductType = 'Jersey' | 'Cap' | 'Flag' | 'AutographedPhoto' | 'Mug' | 'Hoodie' | 'Keychain';

export interface Product {
  id: string;
  name: string;
  description: string;
  productType: ProductType;
  franchiseId: string;
  price: number;
  currency: string;
  imageUrl: string;
  inventoryCount: number;
  isActive: boolean;
  sku: string;
}

export interface Franchise {
  id: string;
  name: string;
  abbreviation: string;
  logoUrl: string;
}

export interface CartItem {
  productId: string;
  productName: string;
  unitPrice: number;
  quantity: number;
  totalAmount: number;
}

export interface Cart {
  userId: string;
  items: CartItem[];
  total: number;
}

export interface OrderItem {
  productId: string;
  productName: string;
  unitPrice: number;
  quantity: number;
  total: number;
}

export interface Order {
  orderId: string;
  userId: string;
  createdAtUtc: string;
  status: string;
  subtotal: number;
  total: number;
  items: OrderItem[];
}
