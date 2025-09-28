import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import { Product, ProductFilters, CatalogState, CatalogActions } from '@/types';

interface CatalogStore extends CatalogState, CatalogActions {}

export const useCatalogStore = create<CatalogStore>()(
  devtools(
    (set, get) => ({

      products: [],
      selectedProduct: null,
      loading: false,
      error: null,
      filters: {},
      searchTerm: '',

      setProducts: (products) => set({ products }),
      
      setSelectedProduct: (product) => set({ selectedProduct: product }),
      
      setLoading: (loading) => set({ loading }),
      
      setError: (error) => set({ error }),
      
      setFilters: (filters) => set({ filters }),
      
      setSearchTerm: (searchTerm) => set({ searchTerm }),
      
      addProduct: (product) =>
        set((state) => ({
          products: [...state.products, product],
        })),
      
      updateProduct: (updatedProduct) =>
        set((state) => ({
          products: state.products.map((product) =>
            product.id === updatedProduct.id ? updatedProduct : product
          ),
          selectedProduct:
            state.selectedProduct?.id === updatedProduct.id
              ? updatedProduct
              : state.selectedProduct,
        })),
      
      removeProduct: (productId) =>
        set((state) => ({
          products: state.products.filter((product) => product.id !== productId),
          selectedProduct:
            state.selectedProduct?.id === productId ? null : state.selectedProduct,
        })),
    }),
    { name: 'CatalogStore' }
  )
);

export const useProducts = () => useCatalogStore((state) => state.products);
export const useSelectedProduct = () => useCatalogStore((state) => state.selectedProduct);
export const useLoading = () => useCatalogStore((state) => state.loading);
export const useError = () => useCatalogStore((state) => state.error);
export const useFilters = () => useCatalogStore((state) => state.filters);
export const useSearchTerm = () => useCatalogStore((state) => state.searchTerm);

export const useCatalogActions = () => ({
  setProducts: useCatalogStore((state) => state.setProducts),
  setSelectedProduct: useCatalogStore((state) => state.setSelectedProduct),
  setLoading: useCatalogStore((state) => state.setLoading),
  setError: useCatalogStore((state) => state.setError),
  setFilters: useCatalogStore((state) => state.setFilters),
  setSearchTerm: useCatalogStore((state) => state.setSearchTerm),
  addProduct: useCatalogStore((state) => state.addProduct),
  updateProduct: useCatalogStore((state) => state.updateProduct),
  removeProduct: useCatalogStore((state) => state.removeProduct),
});

export default useCatalogStore;

