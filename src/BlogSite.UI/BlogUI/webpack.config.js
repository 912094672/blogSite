const webpack = require('webpack');
const path = require('path');
const basePath = path.join(__dirname,'..','wwwroot')
const config = {
  devtool: "inline-source-map",
  entry: [
    'react-hot-loader/patch',
    './src/index.js'
  ],
  output: {
    path: basePath,
    filename: 'bundle.js'
  },
  module: {
    rules: [
      {
        test: /\.(js|jsx)$/,
        use: 'babel-loader',
        exclude: /node_modules/
      },
      {
        test: /\.less$/,
        use: [
          'style-loader',
          'css-loader',
          'less-loader'
        ]
      }
    ]
  },
  resolve: {
    extensions: [
      '.js',
      '.jsx'
    ],
    alias: {
      'react-dom': '@hot-loader/react-dom'
    }
  },
  devServer: {
    port: 8080,
    hot: "only",
    static: {
       directory: path.join(__dirname, './dist'),
       serveIndex: true,
     },
  }
};

module.exports = config;