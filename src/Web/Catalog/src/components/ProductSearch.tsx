import React, { useState, useEffect } from 'react';
import {
  TextField,
  InputAdornment,
  Box,
  Autocomplete,
  Chip,
  IconButton,
} from '@mui/material';
import {
  Search as SearchIcon,
  Clear as ClearIcon,
} from '@mui/icons-material';
import { useQuery } from 'react-query';

import { catalogApi } from '@/services/catalogApi';
import { ProductSearchProps, Product } from '@/types';

const ProductSearch: React.FC<ProductSearchProps> = ({
  onSearch,
  placeholder = 'Search products...',
  initialValue = '',
}) => {
  const [searchTerm, setSearchTerm] = useState(initialValue);
  const [suggestions, setSuggestions] = useState<Product[]>([]);

  const { data: searchResults } = useQuery(
    ['productSearch', searchTerm],
    () => catalogApi.searchProducts(searchTerm),
    {
      enabled: searchTerm.length >= 2,
      onSuccess: (data) => {
        setSuggestions(data.slice(0, 5)); // Limit to 5 suggestions
      },
      staleTime: 30000,
    }
  );

  const handleSearchChange = (value: string) => {
    setSearchTerm(value);
    if (onSearch) {
      onSearch(value);
    }
  };

  const handleClear = () => {
    setSearchTerm('');
    setSuggestions([]);
    if (onSearch) {
      onSearch('');
    }
  };

  const handleSuggestionSelect = (product: Product | null) => {
    if (product) {
      setSearchTerm(product.name);
      if (onSearch) {
        onSearch(product.name);
      }
    }
  };

  return (
    <Box sx={{ width: '100%' }}>
      <Autocomplete
        freeSolo
        options={suggestions}
        getOptionLabel={(option) => 
          typeof option === 'string' ? option : option.name
        }
        renderOption={(props, option) => (
          <Box component="li" {...props}>
            <Box sx={{ flexGrow: 1 }}>
              <Box sx={{ fontWeight: 'medium' }}>{option.name}</Box>
              <Box sx={{ fontSize: '0.875rem', color: 'text.secondary' }}>
                SKU: {option.sku} • ${option.price.toFixed(2)}
                {!option.isInStock && (
                  <Chip size="small" label="Out of Stock" color="error" sx={{ ml: 1 }} />
                )}
              </Box>
            </Box>
          </Box>
        )}
        inputValue={searchTerm}
        onInputChange={(event, newValue) => {
          handleSearchChange(newValue);
        }}
        onChange={(event, newValue) => {
          handleSuggestionSelect(newValue as Product);
        }}
        renderInput={(params) => (
          <TextField
            {...params}
            placeholder={placeholder}
            variant="outlined"
            fullWidth
            InputProps={{
              ...params.InputProps,
              startAdornment: (
                <InputAdornment position="start">
                  <SearchIcon />
                </InputAdornment>
              ),
              endAdornment: (
                <>
                  {searchTerm && (
                    <InputAdornment position="end">
                      <IconButton
                        size="small"
                        onClick={handleClear}
                        edge="end"
                      >
                        <ClearIcon />
                      </IconButton>
                    </InputAdornment>
                  )}
                  {params.InputProps.endAdornment}
                </>
              ),
            }}
          />
        )}
        noOptionsText="No products found"
        loadingText="Searching..."
        clearOnBlur={false}
        selectOnFocus
        handleHomeEndKeys
      />
    </Box>
  );
};

export default ProductSearch;

