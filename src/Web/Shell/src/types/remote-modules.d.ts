

declare module 'catalog/ProductList' {
  const ProductList: React.ComponentType<any>;
  export default ProductList;
}

declare module 'catalog/ProductDetail' {
  const ProductDetail: React.ComponentType<{ productId: number }>;
  export default ProductDetail;
}

declare module 'orders/OrderList' {
  const OrderList: React.ComponentType<any>;
  export default OrderList;
}

declare module 'orders/OrderDetail' {
  const OrderDetail: React.ComponentType<{ orderId: number }>;
  export default OrderDetail;
}

declare module 'orders/Cart' {
  const Cart: React.ComponentType<any>;
  export default Cart;
}

declare global {
  interface Window {
    __webpack_init_sharing__?: (scope: string) => Promise<void>;
    __webpack_share_scopes__?: Record<string, any>;
  }
}

