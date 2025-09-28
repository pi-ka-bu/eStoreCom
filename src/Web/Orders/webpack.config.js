const HtmlWebpackPlugin = require('html-webpack-plugin');
const ModuleFederationPlugin = require('webpack/lib/container/ModuleFederationPlugin');
const webpack = require('webpack');

const mode = process.env.NODE_ENV || 'development';
const isProduction = mode === 'production';

module.exports = {
  mode,
  entry: './src/index.tsx',
  target: 'web',
  devtool: isProduction ? 'source-map' : 'eval-source-map',
  
  resolve: {
    extensions: ['.tsx', '.ts', '.jsx', '.js'],
    alias: {
      '@': require('path').resolve(__dirname, 'src'),
    },
  },

  devServer: {
    port: 3002,
    host: '0.0.0.0',
    historyApiFallback: true,
    hot: true,
    allowedHosts: 'all',
    headers: {
      'Access-Control-Allow-Origin': '*',
      'Access-Control-Allow-Methods': 'GET, POST, PUT, DELETE, PATCH, OPTIONS',
      'Access-Control-Allow-Headers': 'X-Requested-With, content-type, Authorization',
    },
    client: {
      webSocketURL: 'ws://localhost:3002/ws',
    },
  },

  module: {
    rules: [
      {
        test: /\.tsx?$/,
        loader: 'ts-loader',
        exclude: /node_modules/,
      },
      {
        test: /\.css$/i,
        use: ['style-loader', 'css-loader'],
      },
      {
        test: /\.(png|jpe?g|gif|svg|woff|woff2|ttf|eot|ico)$/,
        type: 'asset/resource',
      },
    ],
  },

  plugins: [
    new webpack.DefinePlugin({
      'process.env.NODE_ENV': JSON.stringify(mode),
      'process.env.REACT_APP_CATALOG_API_URL': JSON.stringify(process.env.REACT_APP_CATALOG_API_URL || 'https://localhost:7001/api/v1'),
      'process.env.REACT_APP_ORDERS_API_URL': JSON.stringify(process.env.REACT_APP_ORDERS_API_URL || 'https://localhost:7002/api/v1'),
    }),
    new ModuleFederationPlugin({
      name: 'orders',
      filename: 'remoteEntry.js',
      exposes: {
        './OrderList': './src/components/OrderList.tsx',
        './OrderDetail': './src/components/OrderDetail.tsx',
        './Cart': './src/components/Cart.tsx',
        './OrderSummary': './src/components/OrderSummary.tsx',
      },
      shared: {
        react: {

          singleton: true,
          requiredVersion: '^18.2.0',
          eager: true,
        },
        'react-dom': {
          singleton: true,
          requiredVersion: '^18.2.0',
          eager: true,
        },
        'react-router-dom': {
          singleton: true,
          requiredVersion: '^6.20.1',
          eager: false,
        },
        '@mui/material': {
          singleton: true,
          requiredVersion: '^5.14.18',
          eager: true,
        },
        '@mui/icons-material': {
          singleton: true,
          requiredVersion: '^5.14.18',
          eager: true,
        },
        '@emotion/react': {
          singleton: true,
          requiredVersion: '^11.11.1',
          eager: true,
        },
        '@emotion/styled': {
          singleton: true,
          requiredVersion: '^11.11.0',
          eager: true,
        },
        axios: {
          singleton: true,
          requiredVersion: '^1.6.2',
          eager: true,
        },
        'react-query': {
          singleton: true,
          requiredVersion: '^3.39.0',
          eager: true,
        },
      },
    }),
    new HtmlWebpackPlugin({
      template: './public/index.html',
      title: 'Orders Remote - eStoreCom',
    }),
  ],

  optimization: {
    runtimeChunk: false,
    splitChunks: false,
  },
};

