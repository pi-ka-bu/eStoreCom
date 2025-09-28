import { create } from 'zustand';
import { devtools, persist } from 'zustand/middleware';
import { Cart, CartItem, CartState, CartActions } from '@/types';

interface CartStore extends CartState, CartActions {}

export const useCartStore = create<CartStore>()(
  devtools(
    persist(
      (set, get) => ({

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
        
        addItem: (item) =>
          set((state) => {
            const existingItemIndex = state.cart.items.findIndex(
              (cartItem) => cartItem.productId === item.productId
            );

            let newItems: CartItem[];
            if (existingItemIndex >= 0) {

              newItems = state.cart.items.map((cartItem, index) =>
                index === existingItemIndex
                  ? {
                      ...cartItem,
                      quantity: cartItem.quantity + item.quantity,
                      totalPrice: cartItem.price * (cartItem.quantity + item.quantity),
                    }
                  : cartItem
              );
            } else {

              newItems = [...state.cart.items, item];
            }

            const totalItems = newItems.reduce((sum, cartItem) => sum + cartItem.quantity, 0);
            const totalAmount = newItems.reduce((sum, cartItem) => sum + cartItem.totalPrice, 0);

            return {
              cart: {
                ...state.cart,
                items: newItems,
                totalItems,
                totalAmount,
                updatedAt: new Date().toISOString(),
              },
            };
          }),
        
        updateItem: (productId, quantity) =>
          set((state) => {
            let newItems: CartItem[];
            
            if (quantity <= 0) {

              newItems = state.cart.items.filter(item => item.productId !== productId);
            } else {

              newItems = state.cart.items.map(item =>
                item.productId === productId
                  ? {
                      ...item,
                      quantity,
                      totalPrice: item.price * quantity,
                    }
                  : item
              );
            }

            const totalItems = newItems.reduce((sum, item) => sum + item.quantity, 0);
            const totalAmount = newItems.reduce((sum, item) => sum + item.totalPrice, 0);

            return {
              cart: {
                ...state.cart,
                items: newItems,
                totalItems,
                totalAmount,
                updatedAt: new Date().toISOString(),
              },
            };
          }),
        
        removeItem: (productId) =>
          set((state) => {
            const newItems = state.cart.items.filter(item => item.productId !== productId);
            const totalItems = newItems.reduce((sum, item) => sum + item.quantity, 0);
            const totalAmount = newItems.reduce((sum, item) => sum + item.totalPrice, 0);

            return {
              cart: {
                ...state.cart,
                items: newItems,
                totalItems,
                totalAmount,
                updatedAt: new Date().toISOString(),
              },
            };
          }),
        
        clearCart: () =>
          set({
            cart: {
              items: [],
              totalItems: 0,
              totalAmount: 0,
              currency: 'USD',
              updatedAt: new Date().toISOString(),
            },
          }),
      }),
      {
        name: 'CartStore',
        partialize: (state) => ({ cart: state.cart }), // Only persist cart data
      }
    ),
    { name: 'CartStore' }
  )
);

export const useCart = () => useCartStore((state) => state.cart);
export const useCartItems = () => useCartStore((state) => state.cart.items);
export const useCartTotalItems = () => useCartStore((state) => state.cart.totalItems);
export const useCartTotalAmount = () => useCartStore((state) => state.cart.totalAmount);
export const useCartLoading = () => useCartStore((state) => state.loading);
export const useCartError = () => useCartStore((state) => state.error);

export const useCartActions = () => ({
  setCart: useCartStore((state) => state.setCart),
  setLoading: useCartStore((state) => state.setLoading),
  setError: useCartStore((state) => state.setError),
  addItem: useCartStore((state) => state.addItem),
  updateItem: useCartStore((state) => state.updateItem),
  removeItem: useCartStore((state) => state.removeItem),
  clearCart: useCartStore((state) => state.clearCart),
});

export default useCartStore;

