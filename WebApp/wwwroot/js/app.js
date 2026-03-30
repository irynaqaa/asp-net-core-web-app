'use strict';

import Vue from 'vue';
import App from './App.vue';
import router from './router';
import { ServiceStack } from '@servicestack/vue';

// Integrate ServiceStack with Vue
Vue.use(ServiceStack);

try {
    new Vue({
        el: '#app',
        render: h => h(App),
        router
    });
} catch (error) {
    console.error('Error initializing Vue instance:', error);
}
