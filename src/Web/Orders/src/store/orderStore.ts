import { create } from 'zustand';
import { ordersApi, OrdersApiService, cartApi, CartApiService } from '../services/ordersApi';
import { Order, Cart, OrderStatus } from '../types';

interface OrderState {
  orders: Order[];
  loading: boolean;
  error: string | null;
  filters: {
    status?: string;
    customerId?: string;
  };
}

interface OrderActions {
  setOrders: (orders: Order[]) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  setFilters: (filters: Partial<OrderState['filters']>) => void;
  loadOrders: () => Promise<void>;
  loadOrdersByCustomer: (customerId: string) => Promise<void>;
  loadOrdersByStatus: (status: string) => Promise<void>;
  createOrder: (order: any) => Promise<void>;
  updateOrderStatus: (id: number, status: OrderStatus) => Promise<void>;
  cancelOrder: (id: number, reason?: string) => Promise<void>;
}

interface CartState {
  cart: Cart;
  loading: boolean;
  error: string | null;
}

interface CartActions {
  setCart: (cart: Cart) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  loadCart: () => Promise<void>;
  addToCart: (productId: number, quantity: number) => Promise<void>;
  updateCartItem: (productId: number, quantity: number) => Promise<void>;
  removeFromCart: (productId: number) => Promise<void>;
  clearCart: () => Promise<void>;
  checkout: (customerId: string) => Promise<Order>;
}

type OrderStore = OrderState & OrderActions;
type CartStore = CartState & CartActions;

export const useOrderStore = create<OrderStore>((set, get) => ({
  orders: [],
  loading: false,
  error: null,
  filters: {},
  
  setOrders: (orders) => set({ orders }),
  setLoading: (loading) => set({ loading }),
  setError: (error) => set({ error }),
  setFilters: (filters) => set((state) => ({
    filters: { ...state.filters, ...filters }
  })),

  loadOrders: async () => {
    set({ loading: true, error: null });
    try {
      const orders = await ordersApi.getOrders();
      set({ orders, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to load orders',
        loading: false
      });
    }
  },

  loadOrdersByCustomer: async (customerId: string) => {
    set({ loading: true, error: null });
    try {
      const orders = await ordersApi.getOrdersByCustomer(customerId);
      set({ orders, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to load orders',
        loading: false
      });
    }
  },

  loadOrdersByStatus: async (status: string) => {
    set({ loading: true, error: null });
    try {
      const orders = await ordersApi.getOrdersByStatus(status as any);
      set({ orders, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to load orders',
        loading: false
      });
    }
  },

  createOrder: async (order) => {
    set({ loading: true, error: null });
    try {
      const newOrder = await ordersApi.createOrder(order);
      set((state) => ({
        orders: [...state.orders, newOrder],
        loading: false
      }));
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to create order',
        loading: false
      });
      throw error;
    }
  },

  updateOrderStatus: async (id, status) => {
    set({ loading: true, error: null });
    try {
      const updatedOrder = await ordersApi.updateOrderStatus(id, { status });
      set((state) => ({
        orders: state.orders.map(o => o.id === id ? updatedOrder : o),
        loading: false
      }));
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to update order',
        loading: false
      });
      throw error;
    }
  },

  cancelOrder: async (id, reason) => {
    set({ loading: true, error: null });
    try {
      const cancelledOrder = await ordersApi.cancelOrder(id, reason);
      set((state) => ({
        orders: state.orders.map(o => o.id === id ? cancelledOrder : o),
        loading: false
      }));
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to cancel order',
        loading: false
      });
      throw error;
    }
  },
}));

export const useCartStore = create<CartStore>((set, get) => ({
  cart: {
    items: [],
    totalItems: 0,
    totalAmount: 0,
    currency: 'USD',
    updatedAt: new Date().toISOString(),
  },
  loading: false,
  error: null,
  
  setCart: (cart) => set({ cart }),
  setLoading: (loading) => set({ loading }),
  setError: (error) => set({ error }),

  loadCart: async () => {
    set({ loading: true, error: null });
    try {
      const cart = await cartApi.getCart();
      set({ cart, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to load cart',
        loading: false
      });
    }
  },

  addToCart: async (productId, quantity) => {
    set({ loading: true, error: null });
    try {
      const updatedCart = await cartApi.addToCart({ productId, quantity });
      set({ cart: updatedCart, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to add to cart',
        loading: false
      });
      throw error;
    }
  },

  updateCartItem: async (productId, quantity) => {
    set({ loading: true, error: null });
    try {
      const updatedCart = await cartApi.updateCartItem({ productId, quantity });
      set({ cart: updatedCart, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to update cart',
        loading: false
      });
      throw error;
    }
  },

  removeFromCart: async (productId) => {
    set({ loading: true, error: null });
    try {
      const updatedCart = await cartApi.removeFromCart(productId);
      set({ cart: updatedCart, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to remove from cart',
        loading: false
      });
      throw error;
    }
  },

  clearCart: async () => {
    set({ loading: true, error: null });
    try {
      const clearedCart = await cartApi.clearCart();
      set({ cart: clearedCart, loading: false });
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to clear cart',
        loading: false
      });
      throw error;
    }
  },

  checkout: async (customerId) => {
    set({ loading: true, error: null });
    try {
      const order = await cartApi.checkout(customerId);
      set({ loading: false });
      return order;
    } catch (error) {
      set({
        error: error instanceof Error ? error.message : 'Failed to checkout',
        loading: false
      });
      throw error;
    }
  },
}));
