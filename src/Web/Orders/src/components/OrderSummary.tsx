import React from 'react';
import {
  Card,
  CardContent,
  Typography,
  Box,
  Chip,
  Divider,
  Button,
  Grid,
  Avatar,
} from '@mui/material';
import {
  Visibility as ViewIcon,
  Edit as EditIcon,
  Inventory as InventoryIcon,
} from '@mui/icons-material';
import { format } from 'date-fns';

import { OrderSummaryProps, OrderStatus } from '@/types';

const OrderSummary: React.FC<OrderSummaryProps> = ({
  order,
  showActions = true,
  onStatusUpdate,
}) => {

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

  const handleViewOrder = () => {

    window.dispatchEvent(
      new CustomEvent('viewOrder', {
        detail: { orderId: order.id },
      })
    );
  };

  const handleStatusUpdate = () => {
    if (onStatusUpdate) {


      const nextStatus = getNextStatus(order.status);
      if (nextStatus) {
        onStatusUpdate(order.id, nextStatus);
      }
    }
  };

  const getNextStatus = (currentStatus: OrderStatus): OrderStatus | null => {
    switch (currentStatus) {
      case OrderStatus.Pending:
        return OrderStatus.Confirmed;
      case OrderStatus.Confirmed:
        return OrderStatus.Processing;
      case OrderStatus.Processing:
        return OrderStatus.Shipped;
      case OrderStatus.Shipped:
        return OrderStatus.Delivered;
      default:
        return null;
    }
  };

  return (
    <Card>
      <CardContent>
        {}
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
          <Typography variant="h6">
            Order #{order.id}
          </Typography>
          <Chip
            label={order.status}
            color={getStatusColor(order.status) as any}
            size="small"
          />
        </Box>

        {}
        <Grid container spacing={2} sx={{ mb: 2 }}>
          <Grid item xs={6}>
            <Typography variant="body2" color="text.secondary">
              Date
            </Typography>
            <Typography variant="body2">
              {format(new Date(order.orderDate), 'MMM dd, yyyy')}
            </Typography>
          </Grid>
          
          <Grid item xs={6}>
            <Typography variant="body2" color="text.secondary">
              Customer
            </Typography>
            <Typography variant="body2">
              {order.customerId}
            </Typography>
          </Grid>
          
          <Grid item xs={6}>
            <Typography variant="body2" color="text.secondary">
              Items
            </Typography>
            <Typography variant="body2">
              {order.items.length} items
            </Typography>
          </Grid>
          
          <Grid item xs={6}>
            <Typography variant="body2" color="text.secondary">
              Total
            </Typography>
            <Typography variant="body2" fontWeight="medium" color="primary">
              ${order.totalAmount.toFixed(2)}
            </Typography>
          </Grid>
        </Grid>

        {}
        <Box sx={{ mb: 2 }}>
          <Typography variant="body2" color="text.secondary" gutterBottom>
            Items
          </Typography>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 1 }}>
            {order.items.slice(0, 3).map((item) => (
              <Box key={item.id} sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                <Avatar sx={{ width: 24, height: 24, bgcolor: 'grey.100' }}>
                  <InventoryIcon sx={{ fontSize: 14, color: 'grey.600' }} />
                </Avatar>
                <Typography variant="body2" sx={{ flexGrow: 1 }}>
                  {item.productName}
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  x{item.quantity}
                </Typography>
              </Box>
            ))}
            {order.items.length > 3 && (
              <Typography variant="body2" color="text.secondary">
                +{order.items.length - 3} more items
              </Typography>
            )}
          </Box>
        </Box>

        {}
        {showActions && (
          <>
            <Divider sx={{ mb: 2 }} />
            <Box sx={{ display: 'flex', gap: 1 }}>
              <Button
                size="small"
                startIcon={<ViewIcon />}
                onClick={handleViewOrder}
              >
                View Details
              </Button>
              
              {onStatusUpdate && getNextStatus(order.status) && (
                <Button
                  size="small"
                  variant="outlined"
                  startIcon={<EditIcon />}
                  onClick={handleStatusUpdate}
                >
                  Update Status
                </Button>
              )}
            </Box>
          </>
        )}
      </CardContent>
    </Card>
  );
};

export default OrderSummary;

