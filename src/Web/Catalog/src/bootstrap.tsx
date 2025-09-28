import React from 'react';
import { createRoot } from 'react-dom/client';
import App from './App';

const bootstrap = () => {
  const container = document.getElementById('root');
  if (!container) {
    console.error('Root element not found');
    return;
  }

  const root = createRoot(container);
  root.render(
    <React.StrictMode>
      <App />
    </React.StrictMode>
  );

  console.log('🎉 Catalog Remote Module started successfully');
};

if (process.env.NODE_ENV === 'development' && !window.location.pathname.includes('remoteEntry')) {
  bootstrap();
}

export { default as ProductList } from './components/ProductList';
export { default as ProductDetail } from './components/ProductDetail';
export { default as ProductSearch } from './components/ProductSearch';

