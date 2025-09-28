import React, { useEffect, useState } from 'react';
import {
  Container,
  Typography,
  Box,
  Card,
  CardContent,
  Grid,
  Button,
  Chip,
  Alert,
  CircularProgress,
  TextField,
  InputAdornment,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  IconButton,
} from '@mui/material';
import {
  Search as SearchIcon,
  Visibility as ViewIcon,
  Add as AddIcon,
  FilterList as FilterIcon,
} from '@mui/icons-material';
import { useQuery } from 'react-query';
import { format } from 'date-fns';

import { ordersApi } from '@/services/ordersApi';
import { useOrdersStore, useOrdersActions } from '@/store/ordersStore';
import { OrderListProps, Order, OrderStatus } from '@/types';

const OrderList: React.FC<OrderListProps> = ({
  customerId,
  status,
  onOrderSelect,
}) => {
  const { orders, loading, error, filters } = useOrdersStore();
  const { setOrders, setLoading, setError, setFilters } = useOrdersActions();

  const [searchTerm, setSearchTerm] = useState('');
  const [statusFilter, setStatusFilter] = useState<OrderStatus | ''>('');

  const {
    data: ordersData,
    isLoading,
    error: queryError,
    refetch,
  } = useQuery(
    ['orders', customerId, statusFilter],
    () => {
      if (statusFilter) {
        return ordersApi.getOrdersByStatus(statusFilter);
      }
      if (customerId) {
        return ordersApi.getOrdersByCustomer(customerId);
      }
      return ordersApi.getOrders();
    },
    {
      onSuccess: (data) => {
        setOrders(data);
        setError(null);
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to fetch orders');
      },
      staleTime: 30000, // 30 seconds
      cacheTime: 300000, // 5 minutes
    }
  );

  useEffect(() => {
    setLoading(isLoading);
  }, [isLoading, setLoading]);

  const handleCreateOrder = async () => {
    const newOrder = {
      customerId: `customer-${Date.now()}`,
      items: [
        {
          productId: 1, // Default product ID
          quantity: 1,
          unitPrice: 99.99,
          currency: 'USD',
        },
      ],
    };

    try {
      const createdOrder = await ordersApi.createOrder(newOrder);
      console.log('Order created:', createdOrder);

      refetch();
    } catch (error) {
      console.error('Failed to create order:', error);
    }
  };

  const filteredOrders = (orders || []).filter((order) => {
    if (searchTerm) {
      const searchLower = searchTerm.toLowerCase();
      return (
        order.id.toString().includes(searchLower) ||
        order.customerId.toLowerCase().includes(searchLower) ||
        order.status.toLowerCase().includes(searchLower)
      );
    }
    return true;
  });

  const handleOrderClick = (orderId: number) => {
    if (onOrderSelect) {
      onOrderSelect(orderId);
    } else {

      console.log('Order selected:', orderId);
    }
  };

  const getStatusColor = (status: OrderStatus) => {
    switch (status) {
      case OrderStatus.Pending:
        return 'warning';
      case OrderStatus.Confirmed:
        return 'info';
      case OrderStatus.Processing:
        return 'primary';
      case OrderStatus.Shipped:
        return 'secondary';
      case OrderStatus.Delivered:
        return 'success';
      case OrderStatus.Cancelled:
      case OrderStatus.Refunded:
        return 'error';
      default:
        return 'default';
    }
  };

  if (error || queryError) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error" sx={{ mt: 2 }}>
          {error || (queryError as any)?.message || 'Failed to load orders'}
          <Button onClick={() => refetch()} sx={{ ml: 2 }}>
            Retry
          </Button>
        </Alert>
      </Container>
    );
  }

  return (
    <Container maxWidth="lg">
      <Box sx={{ py: 3 }}>
        {}
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
          <Typography variant="h4" component="h1">
            Orders
          </Typography>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={() => handleCreateOrder()}
          >
            New Order
          </Button>
        </Box>

        {}
        <Card sx={{ mb: 3 }}>
          <CardContent>
            <Grid container spacing={2} alignItems="center">
              <Grid item xs={12} sm={6} md={4}>
                <TextField
                  fullWidth
                  placeholder="Search orders..."
                  value={searchTerm}
                  onChange={(e) => setSearchTerm(e.target.value)}
                  InputProps={{
                    startAdornment: (
                      <InputAdornment position="start">
                        <SearchIcon />
                      </InputAdornment>
                    ),
                  }}
                />
              </Grid>
              
              <Grid item xs={12} sm={6} md={3}>
                <FormControl fullWidth>
                  <InputLabel>Status</InputLabel>
                  <Select
                    value={statusFilter}
                    label="Status"
                    onChange={(e) => setStatusFilter(e.target.value as OrderStatus | '')}
                  >
                    <MenuItem value="">All Statuses</MenuItem>
                    {Object.values(OrderStatus).map((status) => (
                      <MenuItem key={status} value={status}>
                        {status}
                      </MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              
              <Grid item xs={12} sm={12} md={5}>
                <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
                  <Chip
                    icon={<FilterIcon />}
                    label={`${filteredOrders.length} orders`}
                    color="primary"
                    variant="outlined"
                  />
                  {customerId && (
                    <Chip
                      label={`Customer: ${customerId}`}
                      color="secondary"
                      variant="outlined"
                    />
                  )}
                </Box>
              </Grid>
            </Grid>
          </CardContent>
        </Card>

        {}
        {loading && (
          <Box sx={{ display: 'flex', justifyContent: 'center', py: 4 }}>
            <CircularProgress />
          </Box>
        )}

        {}
        {!loading && (
          <Card>
            <TableContainer>
              <Table>
                <TableHead>
                  <TableRow>
                    <TableCell>Order ID</TableCell>
                    <TableCell>Customer</TableCell>
                    <TableCell>Date</TableCell>
                    <TableCell>Status</TableCell>
                    <TableCell>Items</TableCell>
                    <TableCell align="right">Total</TableCell>
                    <TableCell align="center">Actions</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {filteredOrders.map((order) => (
                    <TableRow
                      key={order.id}
                      hover
                      sx={{ cursor: 'pointer' }}
                      onClick={() => handleOrderClick(order.id)}
                    >
                      <TableCell>
                        <Typography variant="body2" fontWeight="medium">
                          #{order.id}
                        </Typography>
                      </TableCell>
                      
                      <TableCell>
                        <Typography variant="body2">
                          {order.customerId}
                        </Typography>
                      </TableCell>
                      
                      <TableCell>
                        <Typography variant="body2">
                          {order.orderDate ? format(new Date(order.orderDate), 'MMM dd, yyyy') : 'N/A'}
                        </Typography>
                        <Typography variant="caption" color="text.secondary">
                          {order.orderDate ? format(new Date(order.orderDate), 'HH:mm') : 'N/A'}
                        </Typography>
                      </TableCell>
                      
                      <TableCell>
                        <Chip
                          label={order.status}
                          color={getStatusColor(order.status) as any}
                          size="small"
                        />
                      </TableCell>
                      
                      <TableCell>
                        <Typography variant="body2">
                          {order.items.length} items
                        </Typography>
                        <Typography variant="caption" color="text.secondary">
                          {order.items.reduce((sum, item) => sum + item.quantity, 0)} units
                        </Typography>
                      </TableCell>
                      
                      <TableCell align="right">
                        <Typography variant="body2" fontWeight="medium">
                          ${order.totalAmount.toFixed(2)}
                        </Typography>
                        <Typography variant="caption" color="text.secondary">
                          {order.currency}
                        </Typography>
                      </TableCell>
                      
                      <TableCell align="center">
                        <IconButton
                          size="small"
                          onClick={(e) => {
                            e.stopPropagation();
                            handleOrderClick(order.id);
                          }}
                        >
                          <ViewIcon />
                        </IconButton>
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
            
            {filteredOrders.length === 0 && !loading && (
              <Box sx={{ textAlign: 'center', py: 4 }}>
                <Typography variant="h6" color="text.secondary">
                  No orders found
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  {searchTerm || statusFilter
                    ? 'Try adjusting your search or filters'
                    : 'No orders have been placed yet'}
                </Typography>
              </Box>
            )}
          </Card>
        )}
      </Box>
    </Container>
  );
};

export default OrderList;

