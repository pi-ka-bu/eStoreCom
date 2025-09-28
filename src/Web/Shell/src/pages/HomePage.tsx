import React from 'react';
import {
  Box,
  Typography,
  Grid,
  Card,
  CardContent,
  CardActions,
  Button,
  Container,
  Paper,
  List,
  ListItem,
  ListItemIcon,
  ListItemText,
} from '@mui/material';
import {
  ShoppingCart as ShoppingCartIcon,
  Inventory as InventoryIcon,
  TrendingUp as TrendingUpIcon,
  Speed as SpeedIcon,
  Security as SecurityIcon,
  Architecture as ArchitectureIcon,
} from '@mui/icons-material';
import { useNavigate } from 'react-router-dom';

const HomePage: React.FC = () => {
  const navigate = useNavigate();

  const features = [
    {
      icon: <InventoryIcon color="primary" />,
      title: 'Product Catalog',
      description: 'Browse our comprehensive product catalog with advanced inventory management.',
      action: () => navigate('/products'),
      buttonText: 'View Products',
    },
    {
      icon: <ShoppingCartIcon color="primary" />,
      title: 'Order Management',
      description: 'Efficient order processing with real-time status tracking.',
      action: () => navigate('/orders'),
      buttonText: 'View Orders',
    },
    {
      icon: <TrendingUpIcon color="primary" />,
      title: 'Analytics Dashboard',
      description: 'Coming soon - Comprehensive analytics and reporting features.',
      action: () => {},
      buttonText: 'Coming Soon',
      disabled: true,
    },
  ];

  const architectureFeatures = [
    'Micro-frontend architecture with Module Federation',
    'Clean Architecture with Domain-Driven Design',
    'CQRS pattern with MediatR',
    'Real-time inventory management',
    'Microservices with independent databases',
    'Comprehensive health monitoring',
  ];

  return (
    <Container maxWidth="lg">
      <Box sx={{ py: 4 }}>
        {}
        <Box sx={{ textAlign: 'center', mb: 6 }}>
          <Typography
            variant="h2"
            component="h1"
            gutterBottom
            sx={{
              fontWeight: 'bold',
              background: 'linear-gradient(45deg, #1976d2 30%, #21CBF3 90%)',
              backgroundClip: 'text',
              WebkitBackgroundClip: 'text',
              WebkitTextFillColor: 'transparent',
            }}
          >
            Welcome to eStoreCom
          </Typography>
          <Typography
            variant="h5"
            color="text.secondary"
            paragraph
            sx={{ maxWidth: 600, mx: 'auto' }}
          >
            A modern e-commerce platform built with cutting-edge technologies and best practices
          </Typography>
          <Button
            variant="contained"
            size="large"
            onClick={() => navigate('/products')}
            sx={{ mt: 2 }}
          >
            Start Shopping
          </Button>
        </Box>

        {}
        <Grid container spacing={4} sx={{ mb: 6 }}>
          {features.map((feature, index) => (
            <Grid item xs={12} md={4} key={index}>
              <Card
                sx={{
                  height: '100%',
                  display: 'flex',
                  flexDirection: 'column',
                  transition: 'transform 0.2s ease-in-out',
                  '&:hover': {
                    transform: 'translateY(-4px)',
                  },
                }}
              >
                <CardContent sx={{ flexGrow: 1 }}>
                  <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
                    {feature.icon}
                    <Typography variant="h6" component="h2" sx={{ ml: 1 }}>
                      {feature.title}
                    </Typography>
                  </Box>
                  <Typography variant="body2" color="text.secondary">
                    {feature.description}
                  </Typography>
                </CardContent>
                <CardActions>
                  <Button
                    size="small"
                    onClick={feature.action}
                    disabled={feature.disabled}
                  >
                    {feature.buttonText}
                  </Button>
                </CardActions>
              </Card>
            </Grid>
          ))}
        </Grid>

        {}
        <Paper sx={{ p: 4, mb: 4 }}>
          <Box sx={{ display: 'flex', alignItems: 'center', mb: 3 }}>
            <ArchitectureIcon color="primary" sx={{ mr: 1 }} />
            <Typography variant="h4" component="h2">
              Modern Architecture
            </Typography>
          </Box>
          <Grid container spacing={4}>
            <Grid item xs={12} md={6}>
              <Typography variant="body1" paragraph>
                eStoreCom is built using modern software architecture patterns and technologies
                to ensure scalability, maintainability, and performance.
              </Typography>
              <Typography variant="body1" paragraph>
                The application follows Clean Architecture principles with Domain-Driven Design,
                implementing microservices with independent databases and comprehensive testing.
              </Typography>
            </Grid>
            <Grid item xs={12} md={6}>
              <List>
                {architectureFeatures.map((feature, index) => (
                  <ListItem key={index} sx={{ py: 0.5 }}>
                    <ListItemIcon>
                      <SpeedIcon color="primary" fontSize="small" />
                    </ListItemIcon>
                    <ListItemText
                      primary={feature}
                      primaryTypographyProps={{ variant: 'body2' }}
                    />
                  </ListItem>
                ))}
              </List>
            </Grid>
          </Grid>
        </Paper>

        {}
        <Paper sx={{ p: 4 }}>
          <Box sx={{ display: 'flex', alignItems: 'center', mb: 3 }}>
            <SecurityIcon color="primary" sx={{ mr: 1 }} />
            <Typography variant="h4" component="h2">
              Technology Stack
            </Typography>
          </Box>
          <Grid container spacing={3}>
            <Grid item xs={12} sm={6} md={3}>
              <Typography variant="h6" gutterBottom>
                Frontend
              </Typography>
              <Typography variant="body2" color="text.secondary">
                React 18, TypeScript, Material-UI, Module Federation
              </Typography>
            </Grid>
            <Grid item xs={12} sm={6} md={3}>
              <Typography variant="h6" gutterBottom>
                Backend
              </Typography>
              <Typography variant="body2" color="text.secondary">
                .NET 8, EF Core, SQL Server, MediatR
              </Typography>
            </Grid>
            <Grid item xs={12} sm={6} md={3}>
              <Typography variant="h6" gutterBottom>
                Architecture
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Clean Architecture, DDD, CQRS, Microservices
              </Typography>
            </Grid>
            <Grid item xs={12} sm={6} md={3}>
              <Typography variant="h6" gutterBottom>
                DevOps
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Docker, Health Checks, Swagger, Testing
              </Typography>
            </Grid>
          </Grid>
        </Paper>
      </Box>
    </Container>
  );
};

export default HomePage;

