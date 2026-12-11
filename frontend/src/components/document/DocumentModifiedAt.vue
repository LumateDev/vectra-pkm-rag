<template>
  <time class="modified-at" :datetime="updatedAt" :title="absoluteTime" :aria-label="label">
    <q-icon class="modified-icon" name="history" size="0.875rem" />
    <span>{{ label }}</span>
  </time>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { useNow } from '@vueuse/core';
const props = defineProps<{ updatedAt: string }>();
const now = useNow({ interval: 60000 });
const absoluteTime = computed(() => new Date(props.updatedAt).toLocaleString('ru-RU'));
const label = computed(() => {
  const minutes = Math.max(
    0,
    Math.floor((now.value.getTime() - Date.parse(props.updatedAt)) / 60000),
  );
  if (minutes === 0) return 'Изменён только что';
  const relative = new Intl.RelativeTimeFormat('ru', { style: 'short' });
  if (minutes < 60) return `Изменён ${relative.format(-minutes, 'minute')}`;
  if (minutes < 1440) return `Изменён ${relative.format(-Math.floor(minutes / 60), 'hour')}`;
  return `Изменён ${new Date(props.updatedAt).toLocaleDateString('ru-RU')}`;
});
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
.modified-at {
  flex-shrink: 0;
  color: theme.token('app-muted');
  font-size: 0.75rem;
  white-space: nowrap;
  margin-inline-end: 0.5rem;
}
.modified-icon {
  display: none;
}
@media (max-width: 767px) {
  .modified-at span {
    display: none;
  }
  .modified-icon {
    display: inline-flex;
  }
  .modified-at {
    margin-inline-end: 0;
  }
}
</style>
