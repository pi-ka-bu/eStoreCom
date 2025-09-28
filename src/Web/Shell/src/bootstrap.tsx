import React from 'react';
import { createRoot } from 'react-dom/client';
import App from './App';

const initializeFederation = async () => {
  try {

    if (typeof window.__webpack_init_sharing__ === 'function') {
      await window.__webpack_init_sharing__('default');
    }
    
    console.log('🚀 Module Federation initialized successfully');
  } catch (error) {
    console.error('❌ Failed to initialize Module Federation:', error);
  }
};

const bootstrap = async () => {

  await initializeFederation();

  const container = document.getElementById('root');
  if (!container) {
    throw new Error('Root element not found');
  }

  const root = createRoot(container);

  const loadingFallback = document.getElementById('loading-fallback');
  if (loadingFallback) {
    loadingFallback.style.display = 'none';
  }

  root.render(
    <React.StrictMode>
      <App />
    </React.StrictMode>
  );
  
  console.log('🎉 eStoreCom Shell Application started successfully');
};

bootstrap().catch((error) => {
  console.error('❌ Failed to bootstrap application:', error);
});

export { bootstrap };

