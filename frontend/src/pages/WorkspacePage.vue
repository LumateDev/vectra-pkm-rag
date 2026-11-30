<template>
  <section class="workspace-page" aria-labelledby="workspace-title">
    <h1 id="workspace-title">{{ activeSpace.name }}</h1>
    <p>Откройте страницу или создайте её в боковом меню.</p>
  </section>
</template>

<script setup lang="ts">
import { useMeta } from 'quasar';
import { useWorkspace } from '../composables/useWorkspace';

const { activeSpace } = useWorkspace();
useMeta(() => ({ title: `${activeSpace.value.name} · VectraPKM` }));
</script>

<style scoped lang="scss">
@use '../css/theme/contract' as theme;

.workspace-page {
  width: min(100%, 47rem);
  padding-block-start: clamp(1rem, 8vh, 5rem);
  overflow-wrap: anywhere;

  h1 {
    margin: 0;
    font-size: clamp(1.75rem, 5vw, 2.5rem);
    line-height: 1.2;
  }

  p {
    margin-block: 0.75rem 0;
    color: theme.token('app-muted');
  }
}
</style>
