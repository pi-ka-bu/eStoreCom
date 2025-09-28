import React, { Suspense, useEffect } from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate, useParams } from 'react-router-dom';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import { CssBaseline, Box } from '@mui/material';
import { QueryClient, QueryClientProvider } from 'react-query';

import Layout from '@/components/Layout';
import LoadingFallback from '@/components/LoadingFallback';
import ErrorBoundary from '@/components/ErrorBoundary';
import NotificationProvider from '@/components/NotificationProvider';

import HomePage from '@/pages/HomePage';
import NotFoundPage from '@/pages/NotFoundPage';

import { useUIStore } from '@/shared/store';

import { checkApiHealth } from '@/shared/services/api';

const ProductList = React.lazy(() => 
  import('catalog/ProductList')
    .then(module => {
      console.log('✅ Successfully loaded ProductList from catalog');
      return module;
    })
    .catch(error => {
      console.error('❌ Failed to load ProductList from catalog:', error);
      return {
        default: () => <div>Product List module not available. Check if Catalog app is running on port 3001.</div>
      };
    })
);

const ProductDetail = React.lazy(() => 
  import('catalog/ProductDetail')
    .then(module => {
      console.log('✅ Successfully loaded ProductDetail from catalog');
      return module;
    })
    .catch(error => {
      console.error('❌ Failed to load ProductDetail from catalog:', error);
      return {
        default: ({ productId }: { productId: number }) => <div>Product Detail module not available for product {productId}. Check if Catalog app is running on port 3001.</div>
      };
    })
);

const OrderList = React.lazy(() => 
  import('orders/OrderList')
    .then(module => {
      console.log('✅ Successfully loaded OrderList from orders');
      return module;
    })
    .catch(error => {
      console.error('❌ Failed to load OrderList from orders:', error);
      return {
        default: () => <div>Order List module not available. Check if Orders app is running on port 3002.</div>
      };
    })
);

const OrderDetail = React.lazy(() => 
  import('orders/OrderDetail')
    .then(module => {
      console.log('✅ Successfully loaded OrderDetail from orders');
      return module;
    })
    .catch(error => {
      console.error('❌ Failed to load OrderDetail from orders:', error);
      return {
        default: ({ orderId }: { orderId: number }) => <div>Order Detail module not available for order {orderId}. Check if Orders app is running on port 3002.</div>
      };
    })
);

const Cart = React.lazy(() => 
  import('orders/Cart')
    .then(module => {
      console.log('✅ Successfully loaded Cart from orders');
      return module;
    })
    .catch(error => {
      console.error('❌ Failed to load Cart from orders:', error);
      return {
        default: () => <div>Cart module not available. Check if Orders app is running on port 3002.</div>
      };
    })
);

const ProductDetailWrapper: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const productId = parseInt(id || '0', 10);
  return <ProductDetail productId={productId} />;
};

const OrderDetailWrapper: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const orderId = parseInt(id || '0', 10);
  return <OrderDetail orderId={orderId} />;
};

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 3,
      staleTime: 5 * 60 * 1000, // 5 minutes
      cacheTime: 10 * 60 * 1000, // 10 minutes
    },
  },
});

const App: React.FC = () => {
  const { theme, setLoading, addNotification } = useUIStore();

  const muiTheme = createTheme({
    palette: {
      mode: theme.mode,
      primary: {
        main: theme.primaryColor,
      },
      secondary: {
        main: theme.secondaryColor,
      },
    },
    typography: {
      fontFamily: '"Roboto", "Helvetica", "Arial", sans-serif',
    },
    components: {
      MuiButton: {
        styleOverrides: {
          root: {
            textTransform: 'none',
          },
        },
      },
    },
  });

  useEffect(() => {
    const checkHealth = async () => {
      setLoading(true);
      try {
        const health = await checkApiHealth();
        
        if (!health.catalog) {
          addNotification({
            type: 'warning',
            message: 'Catalog service is unavailable. Some features may not work.',
            autoHide: false,
          });
        }
        
        if (!health.orders) {
          addNotification({
            type: 'warning',
            message: 'Orders service is unavailable. Some features may not work.',
            autoHide: false,
          });
        }
        
        if (health.catalog && health.orders) {
          addNotification({
            type: 'success',
            message: 'All services are online and ready!',
            duration: 3000,
          });
        }
      } catch (error) {
        addNotification({
          type: 'error',
          message: 'Failed to check service health. Please check your connection.',
          autoHide: false,
        });
      } finally {
        setLoading(false);
      }
    };

    checkHealth();
  }, [setLoading, addNotification]);

  return (
    <QueryClientProvider client={queryClient}>
      <ThemeProvider theme={muiTheme}>
        <CssBaseline />
        <ErrorBoundary>
          <NotificationProvider>
            <Router>
              <Layout>
                <Box sx={{ flexGrow: 1, p: 3 }}>
                  <Suspense fallback={<LoadingFallback />}>
                    <Routes>
                      {}
                      <Route path="/" element={<HomePage />} />
                      
                      {}
                      <Route path="/products" element={<ProductList />} />
                      <Route path="/products/:id" element={<ProductDetailWrapper />} />
                      
                      {}
                      <Route path="/orders" element={<OrderList />} />
                      <Route path="/orders/:id" element={<OrderDetailWrapper />} />
                      
                      {}
                      <Route path="/cart" element={<Cart />} />
                      
                      {}
                      <Route path="/404" element={<NotFoundPage />} />
                      <Route path="*" element={<Navigate to="/404" replace />} />
                    </Routes>
                  </Suspense>
                </Box>
              </Layout>
            </Router>
          </NotificationProvider>
        </ErrorBoundary>
      </ThemeProvider>
    </QueryClientProvider>
  );
};

export default App;

