

export interface Order {
  id: number;
  customerId: string;
  orderDate: string;
  status: OrderStatus;
  totalAmount: number;
  currency: string;
  items: OrderItem[];
  shippingAddress?: Address;
  billingAddress?: Address;
  createdAt: string;
  updatedAt: string;
}

export interface OrderItem {
  id: number;
  orderId: number;
  productId: number;
  productName: string;
  productSku: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  currency: string;
}

export interface Address {
  street: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
}

export enum OrderStatus {
  Pending = 'Pending',
  Confirmed = 'Confirmed',
  Processing = 'Processing',
  Shipped = 'Shipped',
  Delivered = 'Delivered',
  Cancelled = 'Cancelled',
  Refunded = 'Refunded'
}

export interface CreateOrderRequest {
  customerId: string;
  items: CreateOrderItemRequest[];
  shippingAddress?: Address;
  billingAddress?: Address;
}

export interface CreateOrderItemRequest {
  productId: number;
  quantity: number;
}

export interface UpdateOrderStatusRequest {
  status: OrderStatus;
  notes?: string;
}

export interface CartItem {
  productId: number;
  productName: string;
  productSku: string;
  price: number;
  currency: string;
  quantity: number;
  totalPrice: number;
  isInStock: boolean;
  maxQuantity: number;
}

export interface Cart {
  items: CartItem[];
  totalItems: number;
  totalAmount: number;
  currency: string;
  updatedAt: string;
}

export interface AddToCartRequest {
  productId: number;
  quantity: number;
}

export interface UpdateCartItemRequest {
  productId: number;
  quantity: number;
}

export interface OrderListProps {
  customerId?: string;
  status?: OrderStatus;
  onOrderSelect?: (orderId: number) => void;
}

export interface OrderDetailProps {
  orderId: number;
  onStatusUpdate?: (orderId: number, status: OrderStatus) => void;
  onEdit?: (orderId: number) => void;
}

export interface CartProps {
  onCheckout?: (cart: Cart) => void;
  onItemUpdate?: (productId: number, quantity: number) => void;
  onItemRemove?: (productId: number) => void;
}

export interface OrderSummaryProps {
  order: Order;
  showActions?: boolean;
  onStatusUpdate?: (orderId: number, status: OrderStatus) => void;
}

export interface ApiResponse<T> {
  data: T;
  success: boolean;
  message?: string;
  errors?: string[];
}

export interface PaginatedResponse<T> {
  data: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface ApiError {
  message: string;
  status: number;
  errors?: Record<string, string[]>;
}

export interface OrdersState {
  orders: Order[];
  selectedOrder: Order | null;
  loading: boolean;
  error: string | null;
  filters: OrderFilters;
}

export interface CartState {
  cart: Cart;
  loading: boolean;
  error: string | null;
}

export interface OrderFilters {
  status?: OrderStatus;
  customerId?: string;
  dateFrom?: string;
  dateTo?: string;
}

export interface OrdersActions {
  setOrders: (orders: Order[]) => void;
  setSelectedOrder: (order: Order | null) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  setFilters: (filters: OrderFilters) => void;
  addOrder: (order: Order) => void;
  updateOrder: (order: Order) => void;
  removeOrder: (orderId: number) => void;
}

export interface CartActions {
  setCart: (cart: Cart) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  addItem: (item: CartItem) => void;
  updateItem: (productId: number, quantity: number) => void;
  removeItem: (productId: number) => void;
  clearCart: () => void;
}

