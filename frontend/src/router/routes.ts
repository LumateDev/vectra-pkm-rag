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
        alias: '/projects',
        name: 'workspace',
        component: () => import('../pages/WorkspacePage.vue'),
      },
      {
        path: '/projects/:id',
        name: 'project',
        component: () => import('../pages/ProjectPage.vue'),
        props: true,
      },
      {
        path: '/projects/:id/notes/new',
        name: 'new-note',
        component: () => import('../pages/NotePage.vue'),
        props: true,
      },
      {
        path: '/projects/:id/notes/:noteId',
        name: 'note',
        component: () => import('../pages/NotePage.vue'),
        props: true,
      },
    ],
  },
];

export default routes;
