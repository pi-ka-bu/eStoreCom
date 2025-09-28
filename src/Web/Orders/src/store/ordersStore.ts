import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { Order, OrderFilters, OrdersState, OrdersActions } from '@/types';

interface OrdersStore extends OrdersState, OrdersActions {}

export const useOrdersStore = create<OrdersStore>()(
  devtools(
    (set, get) => ({

      orders: [],
      selectedOrder: null,
      loading: false,
      error: null,
      filters: {},

      setOrders: (orders) => set({ orders }),
      
      setSelectedOrder: (order) => set({ selectedOrder: order }),
      
      setLoading: (loading) => set({ loading }),
      
      setError: (error) => set({ error }),
      
      setFilters: (filters) => set({ filters }),
      
      addOrder: (order) =>
        set((state) => ({
          orders: [order, ...state.orders],
        })),
      
      updateOrder: (updatedOrder) =>
        set((state) => ({
          orders: state.orders.map((order) =>
            order.id === updatedOrder.id ? updatedOrder : order
          ),
          selectedOrder:
            state.selectedOrder?.id === updatedOrder.id
              ? updatedOrder
              : state.selectedOrder,
        })),
      
      removeOrder: (orderId) =>
        set((state) => ({
          orders: state.orders.filter((order) => order.id !== orderId),
          selectedOrder:
            state.selectedOrder?.id === orderId ? null : state.selectedOrder,
        })),
    }),
    { name: 'OrdersStore' }
  )
);

export const useOrders = () => useOrdersStore((state) => state.orders);
export const useSelectedOrder = () => useOrdersStore((state) => state.selectedOrder);
export const useOrdersLoading = () => useOrdersStore((state) => state.loading);
export const useOrdersError = () => useOrdersStore((state) => state.error);
export const useOrdersFilters = () => useOrdersStore((state) => state.filters);

export const useOrdersActions = () => ({
  setOrders: useOrdersStore((state) => state.setOrders),
  setSelectedOrder: useOrdersStore((state) => state.setSelectedOrder),
  setLoading: useOrdersStore((state) => state.setLoading),
  setError: useOrdersStore((state) => state.setError),
  setFilters: useOrdersStore((state) => state.setFilters),
  addOrder: useOrdersStore((state) => state.addOrder),
  updateOrder: useOrdersStore((state) => state.updateOrder),
  removeOrder: useOrdersStore((state) => state.removeOrder),
});

export default useOrdersStore;

