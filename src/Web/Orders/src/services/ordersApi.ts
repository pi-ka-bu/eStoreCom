import axios, { AxiosInstance } from 'axios';
import {
  Order,
  CreateOrderRequest,
  UpdateOrderStatusRequest,
  Cart,
  CartItem,
  AddToCartRequest,
  UpdateCartItemRequest,
  OrderStatus,
  ApiError,
} from '@/types';

const API_BASE_URL = process.env.REACT_APP_ORDERS_API_URL || 'https://localhost:7002/api';

const createApiInstance = (): AxiosInstance => {
  const instance = axios.create({
    baseURL: API_BASE_URL,
    timeout: 30000,
    headers: {
      'Content-Type': 'application/json',
    },
  });

  instance.interceptors.request.use(
    (config) => {

      config.headers['X-Correlation-ID'] = `orders-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;

      const token = localStorage.getItem('auth_token');
      if (token) {
        config.headers.Authorization = `Bearer ${token}`;
      }
      
      console.log(`🚀 Orders API Request: ${config.method?.toUpperCase()} ${config.url}`);
      return config;
    },
    (error) => {
      console.error('❌ Orders API Request Error:', error);
      return Promise.reject(error);
    }
  );

  instance.interceptors.response.use(
    (response) => {
      console.log(`✅ Orders API Response: ${response.status} ${response.config.url}`);
      return response;
    },
    (error) => {
      console.error('❌ Orders API Response Error:', error);
      
      const apiError: ApiError = {
        message: error.response?.data?.message || error.message || 'An unexpected error occurred',
        status: error.response?.status || 500,
        errors: error.response?.data?.errors,
      };
      
      return Promise.reject(apiError);
    }
  );

  return instance;
};

const api = createApiInstance();

export class OrdersApiService {

  async getOrders(customerId?: string): Promise<Order[]> {
    const params = customerId ? { customerId } : {};
    const response = await api.get<Order[]>('/orders', { params });
    return response.data;
  }

  async getOrder(id: number): Promise<Order> {
    const response = await api.get<Order>(`/orders/${id}`);
    return response.data;
  }

  async getOrdersByCustomer(customerId: string): Promise<Order[]> {
    const response = await api.get<Order[]>(`/orders/customer/${customerId}`);
    return response.data;
  }

  async getOrdersByStatus(status: OrderStatus): Promise<Order[]> {
    const response = await api.get<Order[]>(`/orders/status/${status}`);
    return response.data;
  }

  async createOrder(order: CreateOrderRequest): Promise<Order> {
    const response = await api.post<Order>('/orders', order);
    return response.data;
  }

  async updateOrderStatus(id: number, request: UpdateOrderStatusRequest): Promise<Order> {
    const response = await api.put<Order>(`/orders/${id}/status`, request);
    return response.data;
  }

  async cancelOrder(id: number, reason?: string): Promise<Order> {
    const response = await api.post<Order>(`/orders/${id}/cancel`, { reason });
    return response.data;
  }

  async healthCheck(): Promise<boolean> {
    try {
      await api.get('/health');
      return true;
    } catch (error) {
      console.warn('Orders API health check failed:', error);
      return false;
    }
  }
}

export class CartApiService {
  private readonly CART_STORAGE_KEY = 'estore_cart';

  async getCart(): Promise<Cart> {
    try {
      const cartData = localStorage.getItem(this.CART_STORAGE_KEY);
      if (cartData) {
        return JSON.parse(cartData);
      }
    } catch (error) {
      console.error('Error loading cart from storage:', error);
    }
    
    return {
      items: [],
      totalItems: 0,
      totalAmount: 0,
      currency: 'USD',
      updatedAt: new Date().toISOString(),
    };
  }

  async addToCart(request: AddToCartRequest): Promise<Cart> {


    const cart = await this.getCart();

    const existingItemIndex = cart.items.findIndex(item => item.productId === request.productId);
    
    if (existingItemIndex >= 0) {

      cart.items[existingItemIndex].quantity += request.quantity;
      cart.items[existingItemIndex].totalPrice = 
        cart.items[existingItemIndex].price * cart.items[existingItemIndex].quantity;
    } else {

      const newItem: CartItem = {
        productId: request.productId,
        productName: `Product ${request.productId}`,
        productSku: `SKU-${request.productId}`,
        price: 29.99, // Simulated price
        currency: 'USD',
        quantity: request.quantity,
        totalPrice: 29.99 * request.quantity,
        isInStock: true,
        maxQuantity: 100,
      };
      cart.items.push(newItem);
    }

    cart.totalItems = cart.items.reduce((sum, item) => sum + item.quantity, 0);
    cart.totalAmount = cart.items.reduce((sum, item) => sum + item.totalPrice, 0);
    cart.updatedAt = new Date().toISOString();

    localStorage.setItem(this.CART_STORAGE_KEY, JSON.stringify(cart));
    
    return cart;
  }

  async updateCartItem(request: UpdateCartItemRequest): Promise<Cart> {
    const cart = await this.getCart();
    const itemIndex = cart.items.findIndex(item => item.productId === request.productId);
    
    if (itemIndex >= 0) {
      if (request.quantity <= 0) {

        cart.items.splice(itemIndex, 1);
      } else {

        cart.items[itemIndex].quantity = request.quantity;
        cart.items[itemIndex].totalPrice = cart.items[itemIndex].price * request.quantity;
      }

      cart.totalItems = cart.items.reduce((sum, item) => sum + item.quantity, 0);
      cart.totalAmount = cart.items.reduce((sum, item) => sum + item.totalPrice, 0);
      cart.updatedAt = new Date().toISOString();

      localStorage.setItem(this.CART_STORAGE_KEY, JSON.stringify(cart));
    }
    
    return cart;
  }

  async removeFromCart(productId: number): Promise<Cart> {
    return this.updateCartItem({ productId, quantity: 0 });
  }

  async clearCart(): Promise<Cart> {
    const emptyCart: Cart = {
      items: [],
      totalItems: 0,
      totalAmount: 0,
      currency: 'USD',
      updatedAt: new Date().toISOString(),
    };
    
    localStorage.setItem(this.CART_STORAGE_KEY, JSON.stringify(emptyCart));
    return emptyCart;
  }

  async checkout(customerId: string): Promise<Order> {
    const cart = await this.getCart();
    
    if (cart.items.length === 0) {
      throw new Error('Cart is empty');
    }
    
    const createOrderRequest: CreateOrderRequest = {
      customerId,
      items: cart.items.map(item => ({
        productId: item.productId,
        quantity: item.quantity,
      })),
    };

    const ordersApi = new OrdersApiService();
    const order = await ordersApi.createOrder(createOrderRequest);

    await this.clearCart();
    
    return order;
  }
}

export const ordersApi = new OrdersApiService();
export const cartApi = new CartApiService();

export default ordersApi;

