

export interface Product {
  id: number;
  name: string;
  description?: string;
  price: number;
  currency: string;
  sku: string;
  isActive: boolean;
  quantity: number;
  reorderLevel: number;
  isInStock: boolean;
  needsReorder: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface CreateProductRequest {
  name: string;
  description?: string;
  price: number;
  currency: string;
  sku: string;
  isActive: boolean;
  initialQuantity?: number;
  reorderLevel?: number;
}

export interface UpdateProductRequest {
  name: string;
  description?: string;
  price: number;
  sku: string;
  isActive: boolean;
}

export interface AddStockRequest {
  quantity: number;
  reason?: string;
}

export interface RemoveStockRequest {
  quantity: number;
  reason?: string;
}

export interface ProductFilters {
  searchTerm?: string;
  category?: string;
  minPrice?: number;
  maxPrice?: number;
  inStockOnly?: boolean;
  needsReorderOnly?: boolean;
}

export interface ProductListProps {
  onProductSelect?: (productId: number) => void;
  searchTerm?: string;
  category?: string;
  filters?: ProductFilters;
}

export interface ProductDetailProps {
  productId: number;
  onAddToCart?: (productId: number, quantity: number) => void;
  onEdit?: (productId: number) => void;
}

export interface ProductSearchProps {
  onSearch?: (searchTerm: string) => void;
  placeholder?: string;
  initialValue?: string;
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

export interface CatalogState {
  products: Product[];
  selectedProduct: Product | null;
  loading: boolean;
  error: string | null;
  filters: ProductFilters;
  searchTerm: string;
}

export interface CatalogActions {
  setProducts: (products: Product[]) => void;
  setSelectedProduct: (product: Product | null) => void;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  setFilters: (filters: ProductFilters) => void;
  setSearchTerm: (searchTerm: string) => void;
  addProduct: (product: Product) => void;
  updateProduct: (product: Product) => void;
  removeProduct: (productId: number) => void;
}

