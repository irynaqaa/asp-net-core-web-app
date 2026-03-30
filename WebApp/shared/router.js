import Vue from 'vue';
import Router from 'vue-router';

Vue.use(Router);

// Define route components
const Home = () => import('@/components/Home.vue');
const About = () => import('@/components/About.vue');

// Create an array of route objects
const routes = [
  { path: '/', component: Home },
  { path: '/about', component: About }
];

// Create the router instance
const router = new Router({
  mode: 'history',
  routes
});

// Export the router instance for use in main.js
export default router;
