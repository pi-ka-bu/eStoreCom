import React, { useState } from 'react';
import {
  Container,
  Grid,
  Card,
  CardContent,
  Typography,
  Button,
  Box,
  Chip,
  Divider,
  TextField,
  Alert,
  CircularProgress,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
} from '@mui/material';
import {
  ShoppingCart as CartIcon,
  Edit as EditIcon,
  Add as AddIcon,
  Remove as RemoveIcon,
  Inventory as InventoryIcon,
  ArrowBack as BackIcon,
  Warning as WarningIcon,
} from '@mui/icons-material';
import { useQuery, useMutation, useQueryClient } from 'react-query';

import { catalogApi } from '@/services/catalogApi';
import { useCatalogActions } from '@/store/catalogStore';
import { Product, ProductDetailProps, AddStockRequest, RemoveStockRequest } from '@/types';

const ProductDetail: React.FC<ProductDetailProps> = ({
  productId,
  onAddToCart,
  onEdit,
}) => {
  const { setSelectedProduct, setError } = useCatalogActions();
  const queryClient = useQueryClient();

  const [cartQuantity, setCartQuantity] = useState(1);
  const [stockDialogOpen, setStockDialogOpen] = useState(false);
  const [stockOperation, setStockOperation] = useState<'add' | 'remove'>('add');
  const [stockQuantity, setStockQuantity] = useState('');
  const [stockReason, setStockReason] = useState('');

  const {
    data: product,
    isLoading,
    error,
    refetch,
  } = useQuery(
    ['product', productId],
    () => catalogApi.getProduct(productId),
    {
      enabled: !!productId && productId > 0,
      onSuccess: (data) => {
        setSelectedProduct(data);
        setError(null);
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to fetch product details');
      },
      staleTime: 30000, // 30 seconds
    }
  );

  const addStockMutation = useMutation(
    (request: AddStockRequest) => catalogApi.addStock(productId, request),
    {
      onSuccess: (updatedProduct) => {
        queryClient.setQueryData(['product', productId], updatedProduct);
        setStockDialogOpen(false);
        setStockQuantity('');
        setStockReason('');
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to add stock');
      },
    }
  );

  const removeStockMutation = useMutation(
    (request: RemoveStockRequest) => catalogApi.removeStock(productId, request),
    {
      onSuccess: (updatedProduct) => {
        queryClient.setQueryData(['product', productId], updatedProduct);
        setStockDialogOpen(false);
        setStockQuantity('');
        setStockReason('');
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to remove stock');
      },
    }
  );

  const handleAddToCart = () => {
    if (onAddToCart) {
      onAddToCart(productId, cartQuantity);
    } else {

      window.dispatchEvent(
        new CustomEvent('addToCart', {
          detail: { productId, quantity: cartQuantity },
        })
      );
    }
  };

  const handleEdit = () => {
    if (onEdit) {
      onEdit(productId);
    } else {
      console.log('Edit product:', productId);
    }
  };

  const handleStockOperation = () => {
    const quantity = parseInt(stockQuantity, 10);
    if (isNaN(quantity) || quantity <= 0) {
      setError('Please enter a valid quantity');
      return;
    }

    const request = {
      quantity,
      reason: stockReason.trim() || undefined,
    };

    if (stockOperation === 'add') {
      addStockMutation.mutate(request);
    } else {
      removeStockMutation.mutate(request);
    }
  };

  const openStockDialog = (operation: 'add' | 'remove') => {
    setStockOperation(operation);
    setStockDialogOpen(true);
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

  if (error || !product) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error" sx={{ mt: 2 }}>
          {error || 'Product not found'}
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
            {product.name}
          </Typography>
          <Button
            variant="outlined"
            startIcon={<EditIcon />}
            onClick={handleEdit}
            sx={{ mr: 1 }}
          >
            Edit
          </Button>
        </Box>

        <Grid container spacing={4}>
          {}
          <Grid item xs={12} md={6}>
            <Card>
              <Box
                sx={{
                  height: 400,
                  backgroundColor: 'grey.100',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                }}
              >
                <InventoryIcon sx={{ fontSize: 120, color: 'grey.400' }} />
              </Box>
            </Card>
          </Grid>

          {}
          <Grid item xs={12} md={6}>
            <Box sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
              {}
              <Box sx={{ mb: 3 }}>
                <Typography variant="h5" gutterBottom>
                  {product.name}
                </Typography>
                
                <Typography variant="body1" color="text.secondary" sx={{ mb: 2 }}>
                  SKU: {product.sku}
                </Typography>
                
                {product.description && (
                  <Typography variant="body1" sx={{ mb: 2 }}>
                    {product.description}
                  </Typography>
                )}
                
                <Typography variant="h4" color="primary" sx={{ mb: 2 }}>
                  ${product.price.toFixed(2)} {product.currency}
                </Typography>
              </Box>

              {}
              <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap', mb: 3 }}>
                <Chip
                  label={product.isInStock ? 'In Stock' : 'Out of Stock'}
                  color={product.isInStock ? 'success' : 'error'}
                />
                
                {product.needsReorder && (
                  <Chip
                    label="Needs Reorder"
                    color="warning"
                    icon={<WarningIcon />}
                  />
                )}
                
                {!product.isActive && (
                  <Chip label="Inactive" color="default" />
                )}
              </Box>

              {}
              <Card variant="outlined" sx={{ mb: 3 }}>
                <CardContent>
                  <Typography variant="h6" gutterBottom>
                    Inventory Management
                  </Typography>
                  
                  <Grid container spacing={2} alignItems="center">
                    <Grid item xs={6}>
                      <Typography variant="body2" color="text.secondary">
                        Current Stock
                      </Typography>
                      <Typography variant="h6">
                        {product.quantity} units
                      </Typography>
                    </Grid>
                    
                    <Grid item xs={6}>
                      <Typography variant="body2" color="text.secondary">
                        Reorder Level
                      </Typography>
                      <Typography variant="h6">
                        {product.reorderLevel} units
                      </Typography>
                    </Grid>
                    
                    <Grid item xs={12}>
                      <Box sx={{ display: 'flex', gap: 1, mt: 1 }}>
                        <Button
                          size="small"
                          variant="outlined"
                          startIcon={<AddIcon />}
                          onClick={() => openStockDialog('add')}
                        >
                          Add Stock
                        </Button>
                        <Button
                          size="small"
                          variant="outlined"
                          startIcon={<RemoveIcon />}
                          onClick={() => openStockDialog('remove')}
                          disabled={product.quantity === 0}
                        >
                          Remove Stock
                        </Button>
                      </Box>
                    </Grid>
                  </Grid>
                </CardContent>
              </Card>

              {}
              <Box sx={{ mt: 'auto' }}>
                <Divider sx={{ mb: 2 }} />
                
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                  <TextField
                    type="number"
                    label="Quantity"
                    value={cartQuantity}
                    onChange={(e) => setCartQuantity(Math.max(1, parseInt(e.target.value) || 1))}
                    inputProps={{ min: 1, max: product.quantity }}
                    sx={{ width: 120 }}
                    size="small"
                  />
                  
                  <Button
                    variant="contained"
                    size="large"
                    startIcon={<CartIcon />}
                    onClick={handleAddToCart}
                    disabled={!product.isInStock || cartQuantity > product.quantity}
                    sx={{ flexGrow: 1 }}
                  >
                    Add to Cart
                  </Button>
                </Box>
                
                {cartQuantity > product.quantity && (
                  <Typography variant="caption" color="error" sx={{ mt: 1, display: 'block' }}>
                    Not enough stock available
                  </Typography>
                )}
              </Box>
            </Box>
          </Grid>
        </Grid>

        {}
        <Dialog open={stockDialogOpen} onClose={() => setStockDialogOpen(false)} maxWidth="sm" fullWidth>
          <DialogTitle>
            {stockOperation === 'add' ? 'Add Stock' : 'Remove Stock'}
          </DialogTitle>
          <DialogContent>
            <TextField
              autoFocus
              margin="dense"
              label="Quantity"
              type="number"
              fullWidth
              variant="outlined"
              value={stockQuantity}
              onChange={(e) => setStockQuantity(e.target.value)}
              inputProps={{ min: 1 }}
              sx={{ mb: 2 }}
            />
            <TextField
              margin="dense"
              label="Reason (optional)"
              fullWidth
              variant="outlined"
              value={stockReason}
              onChange={(e) => setStockReason(e.target.value)}
              multiline
              rows={3}
            />
          </DialogContent>
          <DialogActions>
            <Button onClick={() => setStockDialogOpen(false)}>
              Cancel
            </Button>
            <Button
              onClick={handleStockOperation}
              variant="contained"
              disabled={
                !stockQuantity ||
                isNaN(parseInt(stockQuantity)) ||
                parseInt(stockQuantity) <= 0 ||
                addStockMutation.isLoading ||
                removeStockMutation.isLoading
              }
            >
              {addStockMutation.isLoading || removeStockMutation.isLoading ? (
                <CircularProgress size={20} />
              ) : (
                stockOperation === 'add' ? 'Add Stock' : 'Remove Stock'
              )}
            </Button>
          </DialogActions>
        </Dialog>
      </Box>
    </Container>
  );
};

export default ProductDetail;

