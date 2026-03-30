// Import necessary libraries
import 'bootstrap/dist/css/bootstrap.css';
import Vue from 'vue';
import VueRouter from 'vue-router';
import { createRouter } from './shared/router';

// Use VueRouter
Vue.use(VueRouter);

// Create the router instance
const router = createRouter();

// Initialize the Vue instance
new Vue({
  el: '#app',
  router,
  render: h => h(App), // Assuming `App` is the main application component exported elsewhere
});

// Ensure TypeScript support
// Below line may be required in your tsconfig.json for proper ES6 features
// "lib": ["es6", "dom"]
