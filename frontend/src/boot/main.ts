import { defineBoot } from '#q-app';
import { watch } from 'vue';
import type { Router } from 'vue-router';
import { registerAxiosAuthHandlers } from '../api/axios-instance';
import { useAppStore } from '../stores/app';
import { useAuthStore } from '../stores/auth';

export default defineBoot(({ store, router }) => {
  setupTheme(useAppStore(store));
  setupApi(useAuthStore(store), router);
});

function setupTheme(app: ReturnType<typeof useAppStore>) {
  watch([() => app.themeMode, () => app.themeScheme, () => app.appFontSize], app.applyAppearance, {
    immediate: true,
  });
}

function setupApi(authStore: ReturnType<typeof useAuthStore>, router: Router) {
  registerAxiosAuthHandlers({
    getAccessToken: () => (authStore.isLoggingOut ? null : authStore.accessToken),
    getSessionVersion: authStore.getSessionVersion,
    silentRefresh: authStore.silentRefresh,
  });

  watch(
    () => authStore.isLoggedIn,
    (isLoggedIn) => {
      if (!isLoggedIn && router.currentRoute.value.meta.requiresAuth) {
        void router.replace({ name: 'login' });
      }
    },
  );
}
