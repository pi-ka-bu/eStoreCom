import { create } from 'zustand';
import { devtools, persist } from 'zustand/middleware';
import { AppState, CartItem, Notification, ThemeConfig, UserProfile } from '@/types';

interface UserStore {
  isAuthenticated: boolean;
  profile?: UserProfile;
  login: (profile: UserProfile) => void;
  logout: () => void;
  updateProfile: (updates: Partial<UserProfile>) => void;
}

export const useUserStore = create<UserStore>()(
  devtools(
    persist(
      (set) => ({
        isAuthenticated: false,
        profile: undefined,
        login: (profile) => set({ isAuthenticated: true, profile }),
        logout: () => set({ isAuthenticated: false, profile: undefined }),
        updateProfile: (updates) =>
          set((state) => ({
            profile: state.profile ? { ...state.profile, ...updates } : undefined,
          })),
      }),
      {
        name: 'user-store',
        partialize: (state) => ({ isAuthenticated: state.isAuthenticated, profile: state.profile }),
      }
    ),
    { name: 'UserStore' }
  )
);

interface CartStore {
  items: CartItem[];
  totalItems: number;
  totalAmount: number;
  addItem: (item: Omit<CartItem, 'totalPrice'>) => void;
  removeItem: (productId: number) => void;
  updateQuantity: (productId: number, quantity: number) => void;
  clearCart: () => void;
  getItem: (productId: number) => CartItem | undefined;
}

export const useCartStore = create<CartStore>()(
  devtools(
    persist(
      (set, get) => ({
        items: [],
        totalItems: 0,
        totalAmount: 0,
        
        addItem: (item) =>
          set((state) => {
            const existingItem = state.items.find((i) => i.productId === item.productId);
            let newItems: CartItem[];
            
            if (existingItem) {
              newItems = state.items.map((i) =>
                i.productId === item.productId
                  ? { ...i, quantity: i.quantity + item.quantity, totalPrice: (i.quantity + item.quantity) * i.price }
                  : i
              );
            } else {
              newItems = [...state.items, { ...item, totalPrice: item.quantity * item.price }];
            }
            
            const totalItems = newItems.reduce((sum, i) => sum + i.quantity, 0);
            const totalAmount = newItems.reduce((sum, i) => sum + i.totalPrice, 0);
            
            return { items: newItems, totalItems, totalAmount };
          }),
          
        removeItem: (productId) =>
          set((state) => {
            const newItems = state.items.filter((i) => i.productId !== productId);
            const totalItems = newItems.reduce((sum, i) => sum + i.quantity, 0);
            const totalAmount = newItems.reduce((sum, i) => sum + i.totalPrice, 0);
            
            return { items: newItems, totalItems, totalAmount };
          }),
          
        updateQuantity: (productId, quantity) =>
          set((state) => {
            if (quantity <= 0) {
              get().removeItem(productId);
              return state;
            }
            
            const newItems = state.items.map((i) =>
              i.productId === productId
                ? { ...i, quantity, totalPrice: quantity * i.price }
                : i
            );
            
            const totalItems = newItems.reduce((sum, i) => sum + i.quantity, 0);
            const totalAmount = newItems.reduce((sum, i) => sum + i.totalPrice, 0);
            
            return { items: newItems, totalItems, totalAmount };
          }),
          
        clearCart: () => set({ items: [], totalItems: 0, totalAmount: 0 }),
        
        getItem: (productId) => get().items.find((i) => i.productId === productId),
      }),
      {
        name: 'cart-store',
        partialize: (state) => ({ items: state.items, totalItems: state.totalItems, totalAmount: state.totalAmount }),
      }
    ),
    { name: 'CartStore' }
  )
);

interface UIStore {
  isLoading: boolean;
  theme: ThemeConfig;
  notifications: Notification[];
  setLoading: (loading: boolean) => void;
  setTheme: (theme: Partial<ThemeConfig>) => void;
  addNotification: (notification: Omit<Notification, 'id'>) => void;
  removeNotification: (id: string) => void;
  clearNotifications: () => void;
}

export const useUIStore = create<UIStore>()(
  devtools(
    persist(
      (set, get) => ({
        isLoading: false,
        theme: {
          mode: 'light',
          primaryColor: '#1976d2',
          secondaryColor: '#dc004e',
        },
        notifications: [],
        
        setLoading: (loading) => set({ isLoading: loading }),
        
        setTheme: (themeUpdates) =>
          set((state) => ({
            theme: { ...state.theme, ...themeUpdates },
          })),
          
        addNotification: (notification) =>
          set((state) => {
            const id = `notification-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
            const newNotification = { ...notification, id };

            if (notification.autoHide !== false) {
              setTimeout(() => {
                get().removeNotification(id);
              }, notification.duration || 5000);
            }
            
            return {
              notifications: [...state.notifications, newNotification],
            };
          }),
          
        removeNotification: (id) =>
          set((state) => ({
            notifications: state.notifications.filter((n) => n.id !== id),
          })),
          
        clearNotifications: () => set({ notifications: [] }),
      }),
      {
        name: 'ui-store',
        partialize: (state) => ({ theme: state.theme }),
      }
    ),
    { name: 'UIStore' }
  )
);

export const useAppStore = () => ({
  user: useUserStore(),
  cart: useCartStore(),
  ui: useUIStore(),
});

export const storeActions = {
  user: {
    login: useUserStore.getState().login,
    logout: useUserStore.getState().logout,
    updateProfile: useUserStore.getState().updateProfile,
  },
  cart: {
    addItem: useCartStore.getState().addItem,
    removeItem: useCartStore.getState().removeItem,
    updateQuantity: useCartStore.getState().updateQuantity,
    clearCart: useCartStore.getState().clearCart,
  },
  ui: {
    setLoading: useUIStore.getState().setLoading,
    setTheme: useUIStore.getState().setTheme,
    addNotification: useUIStore.getState().addNotification,
    removeNotification: useUIStore.getState().removeNotification,
    clearNotifications: useUIStore.getState().clearNotifications,
  },
};

