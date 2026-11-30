import { usePreferredDark, useStorage } from '@vueuse/core';
import { defineStore } from 'pinia';
import { Dark } from 'quasar';
import { computed, ref } from 'vue';
import { version as clientVersion } from '../../package.json';
import { getSystem } from '../api/generated/endpoints/system/system';

export type ThemeMode = 'system' | 'light' | 'dark';
export type ThemeScheme = 'neutral-indigo' | 'graphite-mint' | 'steel-amber' | 'pacific-ocean';
export type AppFontSize = 'small' | 'medium' | 'large';

export const useAppStore = defineStore('app', () => {
  const system = getSystem();
  const themeMode = useStorage<ThemeMode>('vectra.theme', 'system');
  const themeScheme = useStorage<ThemeScheme>('vectra.theme-scheme', 'neutral-indigo');
  const appFontSize = useStorage<AppFontSize>('vectra.font-size', 'medium');
  const prefersDark = usePreferredDark();
  const isDark = computed(() =>
    themeMode.value === 'system' ? prefersDark.value : themeMode.value === 'dark',
  );
  const apiVersion = ref<string | null>(null);

  function setTheme(mode: ThemeMode) {
    themeMode.value = mode;
  }

  function setThemeScheme(scheme: ThemeScheme) {
    themeScheme.value = scheme;
  }

  function setAppFontSize(size: AppFontSize) {
    appFontSize.value = size;
  }

  function applyAppearance() {
    if (typeof document === 'undefined') return;

    Dark.set(isDark.value);
    const root = document.documentElement;
    root.setAttribute('data-theme-scheme', themeScheme.value);
    root.setAttribute('data-app-font-size', appFontSize.value);
  }

  async function loadApiVersion() {
    try {
      const response = await system.getVersion();
      apiVersion.value = response.data ?? 'Недоступна';
    } catch {
      apiVersion.value = 'Недоступна';
    }
  }

  return {
    themeMode,
    themeScheme,
    appFontSize,
    clientVersion,
    apiVersion,
    setTheme,
    setThemeScheme,
    setAppFontSize,
    applyAppearance,
    loadApiVersion,
  };
});
