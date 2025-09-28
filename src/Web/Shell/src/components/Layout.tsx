import React, { useState } from 'react';
import {
  AppBar,
  Toolbar,
  Typography,
  IconButton,
  Drawer,
  List,
  ListItem,
  ListItemIcon,
  ListItemText,
  ListItemButton,
  Box,
  Badge,
  Menu,
  MenuItem,
  Avatar,
  Divider,
  Switch,
  FormControlLabel,
} from '@mui/material';
import {
  Menu as MenuIcon,
  Home as HomeIcon,
  Inventory as ProductsIcon,
  ShoppingCart as OrdersIcon,
  ShoppingBag as CartIcon,
  AccountCircle as AccountIcon,
  Brightness4 as DarkModeIcon,
  Brightness7 as LightModeIcon,
} from '@mui/icons-material';
import { useNavigate, useLocation } from 'react-router-dom';

import { useUserStore, useCartStore, useUIStore } from '@/shared/store';

import { NavigationItem } from '@/types';

interface LayoutProps {
  children: React.ReactNode;
}

const Layout: React.FC<LayoutProps> = ({ children }) => {
  const navigate = useNavigate();
  const location = useLocation();

  const { isAuthenticated, profile, logout } = useUserStore();
  const { totalItems } = useCartStore();
  const { theme, setTheme } = useUIStore();

  const [drawerOpen, setDrawerOpen] = useState(false);
  const [accountMenuAnchor, setAccountMenuAnchor] = useState<null | HTMLElement>(null);

  const navigationItems: NavigationItem[] = [
    { label: 'Home', path: '/', icon: 'home' },
    { label: 'Products', path: '/products', icon: 'products' },
    { label: 'Orders', path: '/orders', icon: 'orders' },
    { label: 'Cart', path: '/cart', icon: 'cart' },
  ];

  const getIcon = (iconName: string) => {
    switch (iconName) {
      case 'home': return <HomeIcon />;
      case 'products': return <ProductsIcon />;
      case 'orders': return <OrdersIcon />;
      case 'cart': return <CartIcon />;
      default: return <HomeIcon />;
    }
  };

  const handleDrawerToggle = () => {
    setDrawerOpen(!drawerOpen);
  };

  const handleNavigation = (path: string) => {
    navigate(path);
    setDrawerOpen(false);
  };

  const handleAccountMenuOpen = (event: React.MouseEvent<HTMLElement>) => {
    setAccountMenuAnchor(event.currentTarget);
  };

  const handleAccountMenuClose = () => {
    setAccountMenuAnchor(null);
  };

  const handleThemeToggle = () => {
    setTheme({ mode: theme.mode === 'light' ? 'dark' : 'light' });
  };

  const handleLogout = () => {
    logout();
    handleAccountMenuClose();
    navigate('/');
  };

  const drawerContent = (
    <Box sx={{ width: 250 }} role="presentation">
      <Box sx={{ p: 2, textAlign: 'center' }}>
        <Typography variant="h6" component="div" sx={{ fontWeight: 'bold' }}>
          eStoreCom
        </Typography>
        <Typography variant="body2" color="text.secondary">
          Modern E-commerce
        </Typography>
      </Box>
      <Divider />
      <List>
        {navigationItems.map((item) => (
          <ListItem key={item.path} disablePadding>
            <ListItemButton
              selected={location.pathname === item.path}
              onClick={() => handleNavigation(item.path)}
            >
              <ListItemIcon>
                {item.path === '/cart' ? (
                  <Badge badgeContent={totalItems} color="primary">
                    {getIcon(item.icon || '')}
                  </Badge>
                ) : (
                  getIcon(item.icon || '')
                )}
              </ListItemIcon>
              <ListItemText primary={item.label} />
            </ListItemButton>
          </ListItem>
        ))}
      </List>
      <Divider />
      <Box sx={{ p: 2 }}>
        <FormControlLabel
          control={
            <Switch
              checked={theme.mode === 'dark'}
              onChange={handleThemeToggle}
              icon={<LightModeIcon />}
              checkedIcon={<DarkModeIcon />}
            />
          }
          label={`${theme.mode === 'dark' ? 'Dark' : 'Light'} Mode`}
        />
      </Box>
    </Box>
  );

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      {}
      <AppBar position="static" elevation={1}>
        <Toolbar>
          <IconButton
            color="inherit"
            aria-label="open drawer"
            edge="start"
            onClick={handleDrawerToggle}
            sx={{ mr: 2 }}
          >
            <MenuIcon />
          </IconButton>
          
          <Typography
            variant="h6"
            component="div"
            sx={{ flexGrow: 1, cursor: 'pointer' }}
            onClick={() => navigate('/')}
          >
            eStoreCom
          </Typography>

          {}
          <IconButton
            color="inherit"
            onClick={() => navigate('/cart')}
            sx={{ mr: 1 }}
          >
            <Badge badgeContent={totalItems} color="secondary">
              <CartIcon />
            </Badge>
          </IconButton>

          {}
          <IconButton
            color="inherit"
            onClick={handleAccountMenuOpen}
            aria-label="account menu"
          >
            {isAuthenticated && profile ? (
              <Avatar sx={{ width: 32, height: 32 }}>
                {profile.name.charAt(0).toUpperCase()}
              </Avatar>
            ) : (
              <AccountIcon />
            )}
          </IconButton>
        </Toolbar>
      </AppBar>

      {}
      <Drawer
        anchor="left"
        open={drawerOpen}
        onClose={handleDrawerToggle}
        ModalProps={{
          keepMounted: true, // Better open performance on mobile
        }}
      >
        {drawerContent}
      </Drawer>

      {}
      <Menu
        anchorEl={accountMenuAnchor}
        open={Boolean(accountMenuAnchor)}
        onClose={handleAccountMenuClose}
        anchorOrigin={{
          vertical: 'bottom',
          horizontal: 'right',
        }}
        transformOrigin={{
          vertical: 'top',
          horizontal: 'right',
        }}
      >
        {isAuthenticated ? (
          [
            <MenuItem key="profile" onClick={handleAccountMenuClose}>
              <Typography variant="body2">
                Welcome, {profile?.name || 'User'}!
              </Typography>
            </MenuItem>,
            <Divider key="divider" />,
            <MenuItem key="logout" onClick={handleLogout}>
              Logout
            </MenuItem>,
          ]
        ) : (
          <MenuItem onClick={handleAccountMenuClose}>
            Login / Register
          </MenuItem>
        )}
      </Menu>

      {}
      <Box component="main" sx={{ flexGrow: 1, display: 'flex', flexDirection: 'column' }}>
        {children}
      </Box>

      {}
      <Box
        component="footer"
        sx={{
          py: 2,
          px: 3,
          mt: 'auto',
          backgroundColor: (theme) =>
            theme.palette.mode === 'light' ? theme.palette.grey[200] : theme.palette.grey[800],
        }}
      >
        <Typography variant="body2" color="text.secondary" align="center">
          © 2025 eStoreCom. Built with Module Federation & Clean Architecture.
        </Typography>
      </Box>
    </Box>
  );
};

export default Layout;

