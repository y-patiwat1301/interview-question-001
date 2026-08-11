import { createRouter, createWebHistory } from 'vue-router'

import HomeView from '../views/HomeView.vue'
import Question01View from '../views/Question01View.vue'
import Question02View from '../views/Question02View.vue'
import Question03View from '../views/Question03View.vue'
import Question04View from '../views/Question04View.vue'
import Question05View from '../views/Question05View.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),

  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/question/01',
      name: 'question01',
      component: Question01View,
    },
    {
      path: '/question/02',
      name: 'question02',
      component: Question02View,
    },
    {
      path: '/question/03',
      name: 'question03',
      component: Question03View,
    },
    {
      path: '/question/04',
      name: 'question04',
      component: Question04View,
    },
    {
      path: '/question/05',
      name: 'question05',
      component: Question05View,
    },
  ],
})

export default router