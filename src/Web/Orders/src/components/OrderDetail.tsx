import React, { useState } from 'react';
import {
  Container,
  Typography,
  Box,
  Card,
  CardContent,
  Grid,
  Button,
  Chip,
  Divider,
  Alert,
  CircularProgress,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  TextField,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Avatar,
} from '@mui/material';
import {
  ArrowBack as BackIcon,
  Edit as EditIcon,
  Cancel as CancelIcon,
  LocalShipping as ShippingIcon,
  Person as PersonIcon,
  Inventory as InventoryIcon,
} from '@mui/icons-material';
import { useQuery, useMutation, useQueryClient } from 'react-query';
import { format } from 'date-fns';

import { ordersApi } from '@/services/ordersApi';
import { useOrdersActions } from '@/store/ordersStore';
import { OrderDetailProps, Order, OrderStatus } from '@/types';

const OrderDetail: React.FC<OrderDetailProps> = ({
  orderId,
  onStatusUpdate,
  onEdit,
}) => {
  const { setSelectedOrder, setError } = useOrdersActions();
  const queryClient = useQueryClient();

  const [statusDialogOpen, setStatusDialogOpen] = useState(false);
  const [newStatus, setNewStatus] = useState<OrderStatus>(OrderStatus.Pending);
  const [statusNotes, setStatusNotes] = useState('');

  const {
    data: order,
    isLoading,
    error,
    refetch,
  } = useQuery(
    ['order', orderId],
    () => ordersApi.getOrder(orderId),
    {
      enabled: !!orderId && orderId > 0,
      onSuccess: (data) => {
        setSelectedOrder(data);
        setError(null);
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to fetch order details');
      },
      staleTime: 30000, // 30 seconds
    }
  );

  const updateStatusMutation = useMutation(
    ({ status, notes }: { status: OrderStatus; notes?: string }) =>
      ordersApi.updateOrderStatus(orderId, { status, notes }),
    {
      onSuccess: (updatedOrder) => {
        queryClient.setQueryData(['order', orderId], updatedOrder);
        setStatusDialogOpen(false);
        setStatusNotes('');
        if (onStatusUpdate) {
          onStatusUpdate(orderId, updatedOrder.status);
        }
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to update order status');
      },
    }
  );

  const cancelOrderMutation = useMutation(
    (reason: string) => ordersApi.cancelOrder(orderId, reason),
    {
      onSuccess: (updatedOrder) => {
        queryClient.setQueryData(['order', orderId], updatedOrder);
        if (onStatusUpdate) {
          onStatusUpdate(orderId, updatedOrder.status);
        }
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to cancel order');
      },
    }
  );

  const handleEdit = () => {
    if (onEdit) {
      onEdit(orderId);
    } else {
      console.log('Edit order:', orderId);
    }
  };

  const handleStatusUpdate = () => {
    updateStatusMutation.mutate({ status: newStatus, notes: statusNotes });
  };

  const handleCancelOrder = () => {
    const reason = prompt('Please provide a reason for cancellation:');
    if (reason) {
      cancelOrderMutation.mutate(reason);
    }
  };

  const openStatusDialog = () => {
    if (order) {
      setNewStatus(order.status);
    }
    setStatusDialogOpen(true);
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

  if (isLoading) {
    return (
      <Container maxWidth="lg">
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 4 }}>
          <CircularProgress />
        </Box>
      </Container>
    );
  }

  if (error || !order) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error" sx={{ mt: 2 }}>
          {error || 'Order not found'}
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
        <Box sx={{ display: 'flex', alignItems: 'center', mb: 3 }}>
          <IconButton onClick={() => window.history.back()} sx={{ mr: 2 }}>
            <BackIcon />
          </IconButton>
          <Typography variant="h4" component="h1" sx={{ flexGrow: 1 }}>
            Order #{order.id}
          </Typography>
          <Box sx={{ display: 'flex', gap: 1 }}>
            <Button
              variant="outlined"
              startIcon={<EditIcon />}
              onClick={handleEdit}
            >
              Edit
            </Button>
            {order.status !== OrderStatus.Cancelled && order.status !== OrderStatus.Delivered && (
              <Button
                variant="outlined"
                color="error"
                startIcon={<CancelIcon />}
                onClick={handleCancelOrder}
                disabled={cancelOrderMutation.isLoading}
              >
                Cancel
              </Button>
            )}
          </Box>
        </Box>

        <Grid container spacing={3}>
          {}
          <Grid item xs={12} md={8}>
            <Card sx={{ mb: 3 }}>
              <CardContent>
                <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
                  <Typography variant="h6">Order Summary</Typography>
                  <Chip
                    label={order.status}
                    color={getStatusColor(order.status) as any}
                    onClick={openStatusDialog}
                    clickable
                  />
                </Box>
                
                <Grid container spacing={2}>
                  <Grid item xs={12} sm={6}>
                    <Typography variant="body2" color="text.secondary">
                      Order Date
                    </Typography>
                    <Typography variant="body1">
                      {format(new Date(order.orderDate), 'PPP')}
                    </Typography>
                  </Grid>
                  
                  <Grid item xs={12} sm={6}>
                    <Typography variant="body2" color="text.secondary">
                      Customer ID
                    </Typography>
                    <Typography variant="body1">
                      {order.customerId}
                    </Typography>
                  </Grid>
                  
                  <Grid item xs={12} sm={6}>
                    <Typography variant="body2" color="text.secondary">
                      Total Amount
                    </Typography>
                    <Typography variant="h6" color="primary">
                      ${order.totalAmount.toFixed(2)} {order.currency}
                    </Typography>
                  </Grid>
                  
                  <Grid item xs={12} sm={6}>
                    <Typography variant="body2" color="text.secondary">
                      Items Count
                    </Typography>
                    <Typography variant="body1">
                      {order.items.length} items ({order.items.reduce((sum, item) => sum + item.quantity, 0)} units)
                    </Typography>
                  </Grid>
                </Grid>
              </CardContent>
            </Card>

            {}
            <Card>
              <CardContent>
                <Typography variant="h6" gutterBottom>
                  Order Items
                </Typography>
                
                <TableContainer>
                  <Table>
                    <TableHead>
                      <TableRow>
                        <TableCell>Product</TableCell>
                        <TableCell align="center">Quantity</TableCell>
                        <TableCell align="right">Unit Price</TableCell>
                        <TableCell align="right">Total</TableCell>
                      </TableRow>
                    </TableHead>
                    <TableBody>
                      {order.items.map((item) => (
                        <TableRow key={item.id}>
                          <TableCell>
                            <Box sx={{ display: 'flex', alignItems: 'center' }}>
                              <Avatar sx={{ mr: 2, bgcolor: 'grey.100' }}>
                                <InventoryIcon sx={{ color: 'grey.600' }} />
                              </Avatar>
                              <Box>
                                <Typography variant="body2" fontWeight="medium">
                                  {item.productName}
                                </Typography>
                                <Typography variant="caption" color="text.secondary">
                                  SKU: {item.productSku}
                                </Typography>
                              </Box>
                            </Box>
                          </TableCell>
                          
                          <TableCell align="center">
                            <Typography variant="body2">
                              {item.quantity}
                            </Typography>
                          </TableCell>
                          
                          <TableCell align="right">
                            <Typography variant="body2">
                              ${item.unitPrice.toFixed(2)}
                            </Typography>
                          </TableCell>
                          
                          <TableCell align="right">
                            <Typography variant="body2" fontWeight="medium">
                              ${item.totalPrice.toFixed(2)}
                            </Typography>
                          </TableCell>
                        </TableRow>
                      ))}
                    </TableBody>
                  </Table>
                </TableContainer>
              </CardContent>
            </Card>
          </Grid>

          {}
          <Grid item xs={12} md={4}>
            {}
            <Card sx={{ mb: 3 }}>
              <CardContent>
                <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                  <PersonIcon sx={{ mr: 1 }} />
                  <Typography variant="h6">Customer</Typography>
                </Box>
                
                <Typography variant="body2">
                  Customer ID: {order.customerId}
                </Typography>
              </CardContent>
            </Card>

            {}
            {order.shippingAddress && (
              <Card sx={{ mb: 3 }}>
                <CardContent>
                  <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                    <ShippingIcon sx={{ mr: 1 }} />
                    <Typography variant="h6">Shipping Address</Typography>
                  </Box>
                  
                  <Typography variant="body2">
                    {order.shippingAddress.street}<br />
                    {order.shippingAddress.city}, {order.shippingAddress.state}<br />
                    {order.shippingAddress.postalCode}<br />
                    {order.shippingAddress.country}
                  </Typography>
                </CardContent>
              </Card>
            )}

            {}
            <Card>
              <CardContent>
                <Typography variant="h6" gutterBottom>
                  Order Timeline
                </Typography>
                
                <Box sx={{ display: 'flex', flexDirection: 'column', gap: 1 }}>
                  <Typography variant="body2">
                    <strong>Created:</strong> {format(new Date(order.createdAt), 'PPp')}
                  </Typography>
                  <Typography variant="body2">
                    <strong>Updated:</strong> {format(new Date(order.updatedAt), 'PPp')}
                  </Typography>
                  <Typography variant="body2">
                    <strong>Status:</strong> {order.status}
                  </Typography>
                </Box>
              </CardContent>
            </Card>
          </Grid>
        </Grid>

        {}
        <Dialog open={statusDialogOpen} onClose={() => setStatusDialogOpen(false)} maxWidth="sm" fullWidth>
          <DialogTitle>Update Order Status</DialogTitle>
          <DialogContent>
            <FormControl fullWidth sx={{ mb: 2, mt: 1 }}>
              <InputLabel>Status</InputLabel>
              <Select
                value={newStatus}
                label="Status"
                onChange={(e) => setNewStatus(e.target.value as OrderStatus)}
              >
                {Object.values(OrderStatus).map((status) => (
                  <MenuItem key={status} value={status}>
                    {status}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
            
            <TextField
              fullWidth
              label="Notes (optional)"
              multiline
              rows={3}
              value={statusNotes}
              onChange={(e) => setStatusNotes(e.target.value)}
              placeholder="Add notes about this status change..."
            />
          </DialogContent>
          <DialogActions>
            <Button onClick={() => setStatusDialogOpen(false)}>
              Cancel
            </Button>
            <Button
              onClick={handleStatusUpdate}
              variant="contained"
              disabled={updateStatusMutation.isLoading}
            >
              {updateStatusMutation.isLoading ? (
                <CircularProgress size={20} />
              ) : (
                'Update Status'
              )}
            </Button>
          </DialogActions>
        </Dialog>
      </Box>
    </Container>
  );
};

export default OrderDetail;

