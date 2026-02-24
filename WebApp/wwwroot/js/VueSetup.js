namespace WebApp.wwwroot.js
{
    import Vue from 'vue';
    import Controls from '@servicestack/vue';

    if (typeof Controls.default === 'function' || typeof Controls.default === 'object') {
        Vue.use(Controls.default);
    }

    Vue.config.productionTip = false;
}