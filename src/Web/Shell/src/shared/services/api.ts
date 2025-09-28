import axios, { AxiosInstance, AxiosRequestConfig, AxiosResponse } from 'axios';
import { ApiError, ApiResponse } from '@/types';

const API_CONFIG = {
  CATALOG_BASE_URL: process.env.REACT_APP_CATALOG_API_URL || 'https://localhost:7001/api',
  ORDERS_BASE_URL: process.env.REACT_APP_ORDERS_API_URL || 'https://localhost:7002/api',
  TIMEOUT: 30000,
  RETRY_ATTEMPTS: 3,
};

const createApiInstance = (baseURL: string): AxiosInstance => {
  const instance = axios.create({
    baseURL,
    timeout: API_CONFIG.TIMEOUT,
    headers: {
      'Content-Type': 'application/json',
    },
  });

  instance.interceptors.request.use(
    (config) => {

      config.headers['X-Correlation-ID'] = generateCorrelationId();

      const token = localStorage.getItem('auth_token');
      if (token) {
        config.headers.Authorization = `Bearer ${token}`;
      }
      
      console.log(`🚀 API Request: ${config.method?.toUpperCase()} ${config.url}`);
      return config;
    },
    (error) => {
      console.error('❌ API Request Error:', error);
      return Promise.reject(error);
    }
  );

  instance.interceptors.response.use(
    (response: AxiosResponse) => {
      console.log(`✅ API Response: ${response.status} ${response.config.url}`);
      return response;
    },
    (error) => {
      console.error('❌ API Response Error:', error);
      
      const apiError: ApiError = {
        message: error.response?.data?.message || error.message || 'An unexpected error occurred',
        status: error.response?.status || 500,
        errors: error.response?.data?.errors,
      };

      if (error.response?.status === 401) {

        localStorage.removeItem('auth_token');
        window.location.href = '/login';
      }
      
      return Promise.reject(apiError);
    }
  );

  return instance;
};

export const catalogApi = createApiInstance(API_CONFIG.CATALOG_BASE_URL);
export const ordersApi = createApiInstance(API_CONFIG.ORDERS_BASE_URL);

export class ApiService {
  constructor(private api: AxiosInstance) {}

  async get<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.api.get<T>(url, config);
    return response.data;
  }

  async post<T, D = any>(url: string, data?: D, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.api.post<T>(url, data, config);
    return response.data;
  }

  async put<T, D = any>(url: string, data?: D, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.api.put<T>(url, data, config);
    return response.data;
  }

  async patch<T, D = any>(url: string, data?: D, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.api.patch<T>(url, data, config);
    return response.data;
  }

  async delete<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    const response = await this.api.delete<T>(url, config);
    return response.data;
  }
}

export const catalogService = new ApiService(catalogApi);
export const ordersService = new ApiService(ordersApi);

function generateCorrelationId(): string {
  return `${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
}

export const checkApiHealth = async (): Promise<{
  catalog: boolean;
  orders: boolean;
}> => {
  const results = {
    catalog: false,
    orders: false,
  };

  try {
    await catalogApi.get('/Test/health');
    results.catalog = true;
  } catch (error) {
    console.warn('Catalog API health check failed:', error);
  }

  try {
    await ordersApi.get('/Test/health');
    results.orders = true;
  } catch (error) {
    console.warn('Orders API health check failed:', error);
  }

  return results;
};

export default {
  catalogService,
  ordersService,
  checkApiHealth,
  API_CONFIG,
};

