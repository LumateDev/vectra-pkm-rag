import type { RouteRecordRaw } from 'vue-router';

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    component: () => import('../layouts/AuthLayout.vue'),
    children: [
      { path: '', redirect: { name: 'login' } },
      {
        path: 'login',
        name: 'login',
        component: () => import('../pages/AuthPage.vue'),
        meta: { guestOnly: true },
      },
      {
        path: 'register',
        name: 'register',
        component: () => import('../pages/AuthPage.vue'),
        meta: { guestOnly: true },
      },
      { path: ':catchAll(.*)*', component: () => import('../pages/ErrorNotFound.vue') },
    ],
  },
  {
    path: '/workspace',
    component: () => import('../layouts/WorkspaceLayout.vue'),
    meta: { requiresAuth: true },
    children: [
      {
        path: '',
        name: 'workspace',
        component: () => import('../pages/WorkspacePage.vue'),
      },
      {
        path: '/documents/:id',
        name: 'document',
        component: () => import('../pages/DocumentPage.vue'),
        props: true,
      },
    ],
  },
];

export default routes;
