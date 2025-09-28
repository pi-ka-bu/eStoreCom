import axios, { AxiosInstance } from 'axios';
import {
  Product,
  CreateProductRequest,
  UpdateProductRequest,
  AddStockRequest,
  RemoveStockRequest,
  ApiError,
} from '@/types';

const API_BASE_URL = (process.env.REACT_APP_CATALOG_API_URL || 'https://localhost:7001/api') + '/v1';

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

      config.headers['X-Correlation-ID'] = `catalog-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;

      const token = localStorage.getItem('auth_token');
      if (token) {
        config.headers.Authorization = `Bearer ${token}`;
      }
      
      console.log(`🚀 Catalog API Request: ${config.method?.toUpperCase()} ${config.url}`);
      return config;
    },
    (error) => {
      console.error('❌ Catalog API Request Error:', error);
      return Promise.reject(error);
    }
  );

  instance.interceptors.response.use(
    (response) => {
      console.log(`✅ Catalog API Response: ${response.status} ${response.config.url}`);
      return response;
    },
    (error) => {
      console.error('❌ Catalog API Response Error:', error);
      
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

interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export class CatalogApiService {

  async getProducts(): Promise<Product[]> {
    const response = await api.get<PaginatedResponse<Product>>('/Products');
    return response.data.items; // Extract items from paginated response
  }

  async getProduct(id: number): Promise<Product> {
    const response = await api.get<Product>(`/Products/${id}`);
    return response.data;
  }

  async searchProducts(searchTerm: string): Promise<Product[]> {
    const response = await api.get<PaginatedResponse<Product>>(`/Products/search`, {
      params: { searchTerm },
    });
    return response.data.items; // Extract items from paginated response
  }

  async getProductsNeedingReorder(): Promise<Product[]> {
    const response = await api.get<PaginatedResponse<Product>>('/Products/reorder');
    return response.data.items; // Extract items from paginated response
  }

  async createProduct(product: CreateProductRequest): Promise<Product> {
    const response = await api.post<Product>('/Products', product);
    return response.data;
  }

  async updateProduct(id: number, productData: Partial<Product>): Promise<Product> {
    const response = await api.put<Product>(`/products/${id}`, productData);
    return response.data;
  }

  async addToCart(productId: number, quantity: number): Promise<void> {
    await api.post(`/products/cart/add`, { productId, quantity });
  }

  async deleteProduct(id: number): Promise<void> {
    await api.delete(`/Products/${id}`);
  }

  async addStock(id: number, request: AddStockRequest): Promise<Product> {
    const response = await api.post<Product>(`/Products/${id}/stock/add`, request);
    return response.data;
  }

  async removeStock(id: number, request: RemoveStockRequest): Promise<Product> {
    const response = await api.post<Product>(`/Products/${id}/stock/remove`, request);
    return response.data;
  }

  async healthCheck(): Promise<boolean> {
    try {
      await api.get('/health');
      return true;
    } catch (error) {
      console.warn('Catalog API health check failed:', error);
      return false;
    }
  }
}

export const catalogApi = new CatalogApiService();

export default catalogApi;

