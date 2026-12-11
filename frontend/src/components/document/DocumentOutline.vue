<template>
  <aside v-if="headings.length" class="document-outline" aria-label="Навигация по документу">
    <q-btn
      flat
      round
      dense
      icon="format_list_bulleted"
      size="0.875rem"
      aria-label="Оглавление документа"
    >
      <q-menu class="document-outline-menu">
        <nav class="outline-list" aria-label="Оглавление документа">
          <div class="outline-label">В этом документе</div>
          <button
            v-for="heading in headings"
            :key="heading.index"
            v-close-popup
            type="button"
            :class="`outline-level-${heading.level}`"
            @click="emit('navigate', heading.index)"
          >
            {{ heading.title }}
          </button>
        </nav>
      </q-menu>
    </q-btn>
    <div class="outline-rail" aria-hidden="true">
      <span
        v-for="heading in headings.slice(0, 20)"
        :key="heading.index"
        :class="{ nested: heading.level > 1 }"
      />
    </div>
  </aside>
</template>

<script setup lang="ts">
import type { DocumentHeading } from './editor/types';
defineProps<{ headings: DocumentHeading[] }>();
const emit = defineEmits<{ navigate: [index: number] }>();
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
.document-outline {
  position: fixed;
  inset-inline-end: 0.75rem;
  top: 5.5rem;
  color: theme.token('app-muted');
}
.outline-rail {
  display: grid;
  justify-items: end;
  gap: 0.625rem;
  padding: 0.75rem 0.5rem;
}
.outline-rail span {
  display: block;
  width: 1rem;
  border-top: 2px solid theme.token('app-border');
}
.outline-rail span.nested {
  width: 0.625rem;
}
:global(.document-outline-menu) {
  border: 1px solid theme.token('app-border');
  border-radius: 0.625rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');
}
.outline-list {
  width: min(17rem, calc(100vw - 2rem));
  max-width: 100%;
  max-height: 65dvh;
  overflow-y: auto;
  padding: 0.625rem;
}
.outline-label {
  padding: 0.375rem 0.5rem 0.625rem;
  color: theme.token('app-muted');
  font-size: 0.75rem;
}
.outline-list button {
  display: block;
  width: 100%;
  padding: 0.5rem;
  border: 0;
  border-radius: 0.3125rem;
  background: transparent;
  color: inherit;
  font: inherit;
  font-size: 0.8125rem;
  text-align: left;
  cursor: pointer;
  overflow-wrap: anywhere;
}
.outline-list button:hover {
  background: theme.token('app-surface-soft');
}
.outline-list button.outline-level-2 {
  padding-inline-start: 1rem;
}
.outline-list button.outline-level-3 {
  padding-inline-start: 1.5rem;
}
@media (max-width: 999px) {
  .document-outline {
    top: auto;
    bottom: 1rem;
  }
  .outline-rail {
    display: none;
  }
}
</style>
