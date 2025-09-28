import React, { useEffect, useState } from 'react';
import {
  Container,
  Typography,
  Box,
  Card,
  CardContent,
  Grid,
  Button,
  IconButton,
  TextField,
  Divider,
  Alert,
  CircularProgress,
  Chip,
  Avatar,
} from '@mui/material';
import {
  Add as AddIcon,
  Remove as RemoveIcon,
  Delete as DeleteIcon,
  ShoppingCart as CartIcon,
  Payment as PaymentIcon,
  Inventory as InventoryIcon,
} from '@mui/icons-material';
import { useQuery, useMutation, useQueryClient } from 'react-query';

import { cartApi } from '@/services/ordersApi';
import { useCartStore, useCartActions } from '@/store/cartStore';
import { CartProps, CartItem } from '@/types';

const Cart: React.FC<CartProps> = ({
  onCheckout,
  onItemUpdate,
  onItemRemove,
}) => {
  const { cart, loading, error } = useCartStore();
  const { setCart, setLoading, setError, updateItem, removeItem } = useCartActions();
  const queryClient = useQueryClient();

  const [checkingOut, setCheckingOut] = useState(false);

  const {
    data: cartData,
    isLoading,
    error: queryError,
    refetch,
  } = useQuery(
    ['cart'],
    () => cartApi.getCart(),
    {
      onSuccess: (data) => {
        setCart(data);
        setError(null);
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to fetch cart');
      },
      staleTime: 30000, // 30 seconds
    }
  );

  const updateCartMutation = useMutation(
    ({ productId, quantity }: { productId: number; quantity: number }) =>
      cartApi.updateCartItem({ productId, quantity }),
    {
      onSuccess: (updatedCart, variables) => {
        setCart(updatedCart);
        queryClient.setQueryData(['cart'], updatedCart);
        if (onItemUpdate) {
          onItemUpdate(variables.productId, variables.quantity);
        }
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to update cart item');
      },
    }
  );

  const removeCartMutation = useMutation(
    (productId: number) => cartApi.removeFromCart(productId),
    {
      onSuccess: (updatedCart, productId) => {
        setCart(updatedCart);
        queryClient.setQueryData(['cart'], updatedCart);
        if (onItemRemove) {
          onItemRemove(productId);
        }
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to remove cart item');
      },
    }
  );

  const clearCartMutation = useMutation(
    () => cartApi.clearCart(),
    {
      onSuccess: (updatedCart) => {
        setCart(updatedCart);
        queryClient.setQueryData(['cart'], updatedCart);
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to clear cart');
      },
    }
  );

  useEffect(() => {
    setLoading(isLoading);
  }, [isLoading, setLoading]);

  const handleQuantityChange = (productId: number, newQuantity: number) => {
    if (newQuantity < 1) {
      handleRemoveItem(productId);
      return;
    }
    
    updateItem(productId, newQuantity);
    updateCartMutation.mutate({ productId, quantity: newQuantity });
  };

  const handleRemoveItem = (productId: number) => {
    removeItem(productId);
    removeCartMutation.mutate(productId);
  };

  const handleCheckout = async () => {
    if (cart.items.length === 0) {
      setError('Cart is empty');
      return;
    }

    setCheckingOut(true);
    try {
      if (onCheckout) {
        await onCheckout(cart);
      } else {

        console.log('Checkout initiated with cart:', cart);

        window.dispatchEvent(
          new CustomEvent('checkout', {
            detail: { cart },
          })
        );
      }
    } catch (error: any) {
      setError(error.message || 'Checkout failed');
    } finally {
      setCheckingOut(false);
    }
  };

  if (error || queryError) {
    return (
      <Container maxWidth="md">
        <Alert severity="error" sx={{ mt: 2 }}>
          {error || (queryError as any)?.message || 'Failed to load cart'}
          <Button onClick={() => refetch()} sx={{ ml: 2 }}>
            Retry
          </Button>
        </Alert>
      </Container>
    );
  }

  if (loading) {
    return (
      <Container maxWidth="md">
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 4 }}>
          <CircularProgress />
        </Box>
      </Container>
    );
  }

  return (
    <Container maxWidth="md">
      <Box sx={{ py: 3 }}>
        {}
        <Box sx={{ display: 'flex', alignItems: 'center', mb: 3 }}>
          <CartIcon sx={{ mr: 2, fontSize: 32 }} />
          <Typography variant="h4" component="h1">
            Shopping Cart
          </Typography>
          <Chip
            label={`${cart.totalItems} items`}
            color="primary"
            sx={{ ml: 2 }}
          />
        </Box>

        {cart.items.length === 0 ? (

          <Card>
            <CardContent sx={{ textAlign: 'center', py: 6 }}>
              <CartIcon sx={{ fontSize: 80, color: 'grey.400', mb: 2 }} />
              <Typography variant="h6" color="text.secondary" gutterBottom>
                Your cart is empty
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Add some products to get started
              </Typography>
            </CardContent>
          </Card>
        ) : (

          <Grid container spacing={3}>
            {}
            <Grid item xs={12} md={8}>
              <Card>
                <CardContent>
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
                    <Typography variant="h6">
                      Cart Items ({cart.totalItems})
                    </Typography>
                    <Button
                      size="small"
                      color="error"
                      onClick={() => clearCartMutation.mutate()}
                      disabled={clearCartMutation.isLoading}
                    >
                      Clear Cart
                    </Button>
                  </Box>
                  
                  <Divider sx={{ mb: 2 }} />
                  
                  {cart.items.map((item, index) => (
                    <Box key={item.productId}>
                      <Box sx={{ display: 'flex', alignItems: 'center', py: 2 }}>
                        {}
                        <Avatar
                          sx={{ width: 60, height: 60, mr: 2, bgcolor: 'grey.100' }}
                        >
                          <InventoryIcon sx={{ color: 'grey.600' }} />
                        </Avatar>
                        
                        {}
                        <Box sx={{ flexGrow: 1, mr: 2 }}>
                          <Typography variant="h6" gutterBottom>
                            {item.productName}
                          </Typography>
                          <Typography variant="body2" color="text.secondary" gutterBottom>
                            SKU: {item.productSku}
                          </Typography>
                          <Typography variant="h6" color="primary">
                            ${item.price.toFixed(2)} {item.currency}
                          </Typography>
                          {!item.isInStock && (
                            <Chip size="small" label="Out of Stock" color="error" />
                          )}
                        </Box>
                        
                        {}
                        <Box sx={{ display: 'flex', alignItems: 'center', mr: 2 }}>
                          <IconButton
                            size="small"
                            onClick={() => handleQuantityChange(item.productId, item.quantity - 1)}
                            disabled={updateCartMutation.isLoading}
                          >
                            <RemoveIcon />
                          </IconButton>
                          
                          <TextField
                            size="small"
                            value={item.quantity}
                            onChange={(e) => {
                              const newQuantity = parseInt(e.target.value) || 1;
                              handleQuantityChange(item.productId, newQuantity);
                            }}
                            inputProps={{
                              min: 1,
                              max: item.maxQuantity,
                              style: { textAlign: 'center', width: '60px' },
                            }}
                            sx={{ mx: 1 }}
                          />
                          
                          <IconButton
                            size="small"
                            onClick={() => handleQuantityChange(item.productId, item.quantity + 1)}
                            disabled={updateCartMutation.isLoading || item.quantity >= item.maxQuantity}
                          >
                            <AddIcon />
                          </IconButton>
                        </Box>
                        
                        {}
                        <Box sx={{ minWidth: 100, textAlign: 'right', mr: 2 }}>
                          <Typography variant="h6">
                            ${item.totalPrice.toFixed(2)}
                          </Typography>
                        </Box>
                        
                        {}
                        <IconButton
                          color="error"
                          onClick={() => handleRemoveItem(item.productId)}
                          disabled={removeCartMutation.isLoading}
                        >
                          <DeleteIcon />
                        </IconButton>
                      </Box>
                      
                      {index < cart.items.length - 1 && <Divider />}
                    </Box>
                  ))}
                </CardContent>
              </Card>
            </Grid>
            
            {}
            <Grid item xs={12} md={4}>
              <Card>
                <CardContent>
                  <Typography variant="h6" gutterBottom>
                    Order Summary
                  </Typography>
                  
                  <Divider sx={{ mb: 2 }} />
                  
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 1 }}>
                    <Typography variant="body2">
                      Items ({cart.totalItems}):
                    </Typography>
                    <Typography variant="body2">
                      ${cart.totalAmount.toFixed(2)}
                    </Typography>
                  </Box>
                  
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 1 }}>
                    <Typography variant="body2">
                      Shipping:
                    </Typography>
                    <Typography variant="body2">
                      Free
                    </Typography>
                  </Box>
                  
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 1 }}>
                    <Typography variant="body2">
                      Tax:
                    </Typography>
                    <Typography variant="body2">
                      ${(cart.totalAmount * 0.1).toFixed(2)}
                    </Typography>
                  </Box>
                  
                  <Divider sx={{ my: 2 }} />
                  
                  <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 3 }}>
                    <Typography variant="h6">
                      Total:
                    </Typography>
                    <Typography variant="h6" color="primary">
                      ${(cart.totalAmount * 1.1).toFixed(2)} {cart.currency}
                    </Typography>
                  </Box>
                  
                  <Button
                    variant="contained"
                    size="large"
                    fullWidth
                    startIcon={<PaymentIcon />}
                    onClick={handleCheckout}
                    disabled={checkingOut || cart.items.length === 0}
                  >
                    {checkingOut ? (
                      <CircularProgress size={20} />
                    ) : (
                      'Proceed to Checkout'
                    )}
                  </Button>
                </CardContent>
              </Card>
            </Grid>
          </Grid>
        )}
      </Box>
    </Container>
  );
};

export default Cart;

