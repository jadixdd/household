import { createRouter, createWebHistory } from 'vue-router';
import Home from '../views/Home.vue';
import Login from '../views/Login.vue';
import MainPage from '../views/MainPage.vue';

const routes = [
  { path: '/', component: Home },
  { path: '/login', component: Login },
  { path: '/main', component: MainPage }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

// Заглушка для проверки авторизации
const isAuthenticated = false; // Замените на реальную логику позже (например, проверку токена)

router.beforeEach((to, from, next) => {
  if (to.path === '/' && isAuthenticated) {
    next('/main'); // Если авторизован, перенаправляем на MainPage
  } else if (to.path === '/main' && !isAuthenticated) {
    next('/'); // Если не авторизован, перенаправляем на Home
  } else {
    next(); // Иначе продолжаем на текущий маршрут
  }
});

export default router;
