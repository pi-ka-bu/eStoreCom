import React, { useEffect, useState } from 'react';
import {
  Grid,
  Card,
  CardContent,
  CardActions,
  CardMedia,
  Typography,
  Button,
  Box,
  Chip,
  IconButton,
  Alert,
  CircularProgress,
  Container,
  TextField,
  InputAdornment,
  FormControlLabel,
  Switch,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Snackbar,
} from '@mui/material';
import {
  Add as AddIcon,
  Search as SearchIcon,
  ShoppingCart as CartIcon,
  Inventory as InventoryIcon,
  Warning as WarningIcon,
  Edit as EditIcon,
} from '@mui/icons-material';
import { useQuery } from 'react-query';

import { catalogApi } from '@/services/catalogApi';
import { useCatalogStore, useCatalogActions } from '@/store/catalogStore';
import { Product, ProductListProps } from '@/types';

const ProductList: React.FC<ProductListProps> = ({
  onProductSelect,
  searchTerm: externalSearchTerm,
  category,
  filters = {},
}) => {
  const { products, loading, error, searchTerm } = useCatalogStore();
  const { setProducts, setLoading, setError, setSearchTerm } = useCatalogActions();

  const [localSearchTerm, setLocalSearchTerm] = useState(externalSearchTerm || searchTerm || '');
  const [showOutOfStock, setShowOutOfStock] = useState(true); // Show out of stock by default
  const [showReorderNeeded, setShowReorderNeeded] = useState(false);

  const [addProductOpen, setAddProductOpen] = useState(false);
  const [editProductOpen, setEditProductOpen] = useState(false);
  const [selectedProduct, setSelectedProduct] = useState<Product | null>(null);
  const [snackbarOpen, setSnackbarOpen] = useState(false);
  const [snackbarMessage, setSnackbarMessage] = useState('');

  const [productForm, setProductForm] = useState({
    name: '',
    description: '',
    price: 0,
    currency: 'USD',
    sku: '',
    isActive: true,
    initialQuantity: 0,
    reorderLevel: 5,
  });

  const {
    data: productsData,
    isLoading,
    error: queryError,
    refetch,
  } = useQuery(
    ['products', localSearchTerm],
    () => {
      if (localSearchTerm.trim()) {
        return catalogApi.searchProducts(localSearchTerm.trim());
      }
      return catalogApi.getProducts();
    },
    {
      onSuccess: (data) => {
        console.log('Products loaded from API:', data);
        setProducts(data);
        setError(null);
      },
      onError: (error: any) => {
        setError(error.message || 'Failed to fetch products');
      },
      staleTime: 30000, // 30 seconds
      cacheTime: 300000, // 5 minutes
    }
  );

  useEffect(() => {
    setLoading(isLoading);
  }, [isLoading, setLoading]);

  const handleSearch = (value: string) => {
    setLocalSearchTerm(value);
    setSearchTerm(value);
  };

  const filteredProducts = (Array.isArray(products) ? products : []).filter((product) => {
    console.log('🔍 Filtering product:', {
      name: product.name,
      quantity: product.quantity,
      isInStock: product.isInStock,
      needsReorder: product.needsReorder,
      reorderLevel: product.reorderLevel,
      showOutOfStock,
      showReorderNeeded
    });

    if (!showOutOfStock && (!product.isInStock || product.quantity <= 0)) {
      console.log('❌ Filtered out (not in stock):', product.name);
      return false;
    }

    if (showReorderNeeded && (!product.needsReorder || product.quantity > product.reorderLevel)) {
      console.log('❌ Filtered out (does not need reorder):', product.name);
      return false;
    }

    if (category && !product.name.toLowerCase().includes(category.toLowerCase())) {
      console.log('❌ Filtered out (category):', product.name);
      return false;
    }

    console.log('✅ Passed filter:', product.name);
    return true;
  });

  const handleProductClick = (productId: number) => {
    if (onProductSelect) {
      onProductSelect(productId);
    }
  };

  const handleAddProduct = () => {
    setProductForm({
      name: '',
      description: '',
      price: 0,
      currency: 'USD',
      sku: '',
      isActive: true,
      initialQuantity: 0,
      reorderLevel: 5,
    });
    setAddProductOpen(true);
  };

  const handleCreateProduct = async () => {
    try {
      const createdProduct = await catalogApi.createProduct(productForm);
      console.log('Product created:', createdProduct);
      setSnackbarMessage('Product created successfully!');
      setSnackbarOpen(true);
      setAddProductOpen(false);
      refetch();
    } catch (error) {
      console.error('Failed to create product:', error);
      const errorMessage = error instanceof Error ? error.message : 'Failed to create product';
      setSnackbarMessage(errorMessage);
      setSnackbarOpen(true);
    }
  };

  const handleEditProduct = (product: Product) => {
    setSelectedProduct(product);
    setProductForm({
      name: product.name,
      description: product.description || '',
      price: product.price,
      currency: product.currency,
      sku: product.sku,
      isActive: product.isActive,
      initialQuantity: product.quantity,
      reorderLevel: product.reorderLevel,
    });
    setEditProductOpen(true);
  };

  const handleUpdateProduct = async () => {
    if (!selectedProduct) return;

    console.log('🔄 Update Product clicked for:', selectedProduct.name);
    console.log('📝 Sending update data:', {
      name: productForm.name,
      description: productForm.description,
      price: productForm.price,
      sku: productForm.sku,
      isActive: productForm.isActive,
    });

    try {
      console.log('📡 Sending update request...');

      const updatedProduct = await catalogApi.updateProduct(selectedProduct.id, {
        name: productForm.name,
        description: productForm.description,
        price: productForm.price,
        sku: productForm.sku,
        isActive: productForm.isActive,
      });

      console.log('✅ Product updated successfully:', updatedProduct);
      setSnackbarMessage('Product updated successfully!');
      setSnackbarOpen(true);
      setEditProductOpen(false);
      refetch();
    } catch (error) {
      console.error('❌ Failed to update product:', error);
      console.error('❌ Error details:', error);
      const errorMessage = error instanceof Error ? error.message : 'Unknown error';
      setSnackbarMessage(`Failed to update product: ${errorMessage}`);
      setSnackbarOpen(true);
    }
  };

  const handleAddToCart = async (product: Product) => {
    console.log('🛒 Add to Cart clicked for:', product.name);
    try {
      await catalogApi.addToCart(product.id, 1);
      setSnackbarMessage(`${product.name} added to cart!`);
      setSnackbarOpen(true);
      console.log('✅ Add to cart request sent to Catalog API for:', product.name);
    } catch (error) {
      console.error('❌ Failed to send add to cart request:', error);
      const errorMessage = error instanceof Error ? error.message : 'Failed to add to cart';
      setSnackbarMessage(errorMessage);
      setSnackbarOpen(true);
    }
  };

  if (error || queryError) {
    return (
      <Container maxWidth="lg">
        <Alert severity="error" sx={{ mt: 2 }}>
          {error || (queryError as any)?.message || 'Failed to load products'}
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
            Product Catalog
          </Typography>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={() => handleAddProduct()}
          >
            Add Product
          </Button>
        </Box>

        {}
        <Box sx={{ mb: 3 }}>
          <TextField
            fullWidth
            placeholder="Search products..."
            value={localSearchTerm}
            onChange={(e) => handleSearch(e.target.value)}
            InputProps={{
              startAdornment: (
                <InputAdornment position="start">
                  <SearchIcon />
                </InputAdornment>
              ),
            }}
            sx={{ mb: 2 }}
          />
          
          <Box sx={{ display: 'flex', gap: 2, flexWrap: 'wrap' }}>
            <FormControlLabel
              control={
                <Switch
                  checked={!showOutOfStock}
                  onChange={(e) => setShowOutOfStock(!e.target.checked)}
                />
              }
              label="In Stock Only"
            />
            <FormControlLabel
              control={
                <Switch
                  checked={showReorderNeeded}
                  onChange={(e) => setShowReorderNeeded(e.target.checked)}
                />
              }
              label="Needs Reorder Only"
            />
          </Box>
        </Box>

        {}
        {loading && (
          <Box sx={{ display: 'flex', justifyContent: 'center', py: 4 }}>
            <CircularProgress />
          </Box>
        )}

        {}
        {!loading && (
          <>
            <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
              Showing {filteredProducts.length} products
            </Typography>
            
            <Grid container spacing={3}>
              {filteredProducts.map((product) => (
                <Grid item xs={12} sm={6} md={4} lg={3} key={product.id}>
                  <Card
                    sx={{
                      height: '100%',
                      display: 'flex',
                      flexDirection: 'column',
                      cursor: 'pointer',
                      transition: 'transform 0.2s ease-in-out',
                      '&:hover': {
                        transform: 'translateY(-4px)',
                      },
                    }}
                    onClick={() => handleProductClick(product.id)}
                  >
                    <CardMedia
                      sx={{
                        height: 200,
                        backgroundColor: 'grey.100',
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                      }}
                    >
                      <InventoryIcon sx={{ fontSize: 60, color: 'grey.400' }} />
                    </CardMedia>
                    
                    <CardContent sx={{ flexGrow: 1 }}>
                      <Typography gutterBottom variant="h6" component="h2" noWrap>
                        {product.name}
                      </Typography>
                      
                      <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
                        SKU: {product.sku}
                      </Typography>
                      
                      {product.description && (
                        <Typography
                          variant="body2"
                          color="text.secondary"
                          sx={{
                            mb: 2,
                            overflow: 'hidden',
                            textOverflow: 'ellipsis',
                            display: '-webkit-box',
                            WebkitLineClamp: 2,
                            WebkitBoxOrient: 'vertical',
                          }}
                        >
                          {product.description}
                        </Typography>
                      )}
                      
                      <Typography variant="h6" color="primary" sx={{ mb: 1 }}>
                        ${product.price.toFixed(2)} {product.currency}
                      </Typography>
                      
                      <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap', mb: 1 }}>
                        <Chip
                          size="small"
                          label={`Stock: ${product.quantity}`}
                          color={product.isInStock ? 'success' : 'error'}
                          variant="outlined"
                        />
                        
                        {product.needsReorder && (
                          <Chip
                            size="small"
                            label="Reorder"
                            color="warning"
                            icon={<WarningIcon />}
                            variant="outlined"
                          />
                        )}
                        
                        {!product.isActive && (
                          <Chip
                            size="small"
                            label="Inactive"
                            color="default"
                            variant="outlined"
                          />
                        )}
                      </Box>
                    </CardContent>
                    
                    <CardActions sx={{ justifyContent: 'space-between', px: 2, pb: 2 }}>
                      <Button
                        size="small"
                        startIcon={<CartIcon />}
                        onClick={(e) => {
                          e.stopPropagation();
                          handleAddToCart(product);
                        }}
                        disabled={!(product.quantity > 0)}
                      >
                        Add to Cart
                      </Button>
                      
                      <IconButton
                        size="small"
                        onClick={(e) => {
                          e.stopPropagation();
                          handleEditProduct(product);
                        }}
                        title="Edit Product"
                      >
                        <EditIcon />
                      </IconButton>
                    </CardActions>
                  </Card>
                </Grid>
              ))}
            </Grid>
            
            {filteredProducts.length === 0 && !loading && (
              <Box sx={{ textAlign: 'center', py: 4 }}>
                <Typography variant="h6" color="text.secondary">
                  No products found
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  Try adjusting your search or filters
                </Typography>
              </Box>
            )}
          </>
        )}
      </Box>

      {}
      <Dialog open={addProductOpen} onClose={() => setAddProductOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Add New Product</DialogTitle>
        <DialogContent>
          <Box sx={{ pt: 2 }}>
            <TextField
              fullWidth
              label="Product Name"
              value={productForm.name}
              onChange={(e) => setProductForm({ ...productForm, name: e.target.value })}
              margin="normal"
              required
            />
            <TextField
              fullWidth
              label="Description"
              value={productForm.description}
              onChange={(e) => setProductForm({ ...productForm, description: e.target.value })}
              margin="normal"
              multiline
              rows={3}
            />
            <Grid container spacing={2}>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Price"
                  type="number"
                  value={productForm.price}
                  onChange={(e) => setProductForm({ ...productForm, price: parseFloat(e.target.value) || 0 })}
                  margin="normal"
                  required
                />
              </Grid>
              <Grid item xs={6}>
                <FormControl fullWidth margin="normal">
                  <InputLabel>Currency</InputLabel>
                  <Select
                    value={productForm.currency}
                    onChange={(e) => setProductForm({ ...productForm, currency: e.target.value })}
                    label="Currency"
                  >
                    <MenuItem value="USD">USD</MenuItem>
                    <MenuItem value="EUR">EUR</MenuItem>
                    <MenuItem value="GBP">GBP</MenuItem>
                  </Select>
                </FormControl>
              </Grid>
            </Grid>
            <TextField
              fullWidth
              label="SKU"
              value={productForm.sku}
              onChange={(e) => setProductForm({ ...productForm, sku: e.target.value })}
              margin="normal"
              required
            />
            <Grid container spacing={2}>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Initial Quantity"
                  type="number"
                  value={productForm.initialQuantity}
                  onChange={(e) => setProductForm({ ...productForm, initialQuantity: parseInt(e.target.value) || 0 })}
                  margin="normal"
                />
              </Grid>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Reorder Level"
                  type="number"
                  value={productForm.reorderLevel}
                  onChange={(e) => setProductForm({ ...productForm, reorderLevel: parseInt(e.target.value) || 0 })}
                  margin="normal"
                />
              </Grid>
            </Grid>
            <FormControlLabel
              control={
                <Switch
                  checked={productForm.isActive}
                  onChange={(e) => setProductForm({ ...productForm, isActive: e.target.checked })}
                />
              }
              label="Active Product"
              sx={{ mt: 2 }}
            />
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setAddProductOpen(false)}>Cancel</Button>
          <Button onClick={handleCreateProduct} variant="contained">Add Product</Button>
        </DialogActions>
      </Dialog>

      {}
      <Dialog open={editProductOpen} onClose={() => setEditProductOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Edit Product</DialogTitle>
        <DialogContent>
          <Box sx={{ pt: 2 }}>
            <TextField
              fullWidth
              label="Product Name"
              value={productForm.name}
              onChange={(e) => setProductForm({ ...productForm, name: e.target.value })}
              margin="normal"
              required
            />
            <TextField
              fullWidth
              label="Description"
              value={productForm.description}
              onChange={(e) => setProductForm({ ...productForm, description: e.target.value })}
              margin="normal"
              multiline
              rows={3}
            />
            <Grid container spacing={2}>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Price"
                  type="number"
                  value={productForm.price}
                  onChange={(e) => setProductForm({ ...productForm, price: parseFloat(e.target.value) || 0 })}
                  margin="normal"
                  required
                />
              </Grid>
              <Grid item xs={6}>
                <TextField
                  fullWidth
                  label="Currency"
                  value={productForm.currency}
                  margin="normal"
                  disabled
                />
              </Grid>
            </Grid>
            <TextField
              fullWidth
              label="SKU"
              value={productForm.sku}
              onChange={(e) => setProductForm({ ...productForm, sku: e.target.value })}
              margin="normal"
              required
            />
            <FormControlLabel
              control={
                <Switch
                  checked={productForm.isActive}
                  onChange={(e) => setProductForm({ ...productForm, isActive: e.target.checked })}
                />
              }
              label="Active Product"
              sx={{ mt: 2 }}
            />
          </Box>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setEditProductOpen(false)}>Cancel</Button>
          <Button onClick={handleUpdateProduct} variant="contained">Update Product</Button>
        </DialogActions>
      </Dialog>

      {}
      <Snackbar
        open={snackbarOpen}
        autoHideDuration={3000}
        onClose={() => setSnackbarOpen(false)}
        message={snackbarMessage}
      />
    </Container>
  );
};

export default ProductList;

