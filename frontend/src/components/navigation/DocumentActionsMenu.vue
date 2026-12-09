<template>
  <q-menu v-model="open" class="document-actions-menu">
    <div class="document-menu-content">
      <q-list dense>
        <q-item disable>
          <q-item-section avatar><q-icon name="star_border" /></q-item-section>
          <q-item-section>В избранное</q-item-section>
        </q-item>
        <q-separator class="menu-divider" />
        <q-item disable>
          <q-item-section avatar><q-icon name="content_copy" /></q-item-section>
          <q-item-section>Дублировать</q-item-section>
        </q-item>
        <q-item clickable v-close-popup :disable="!canRename" @click="emit('rename')">
          <q-item-section avatar><q-icon name="edit" /></q-item-section>
          <q-item-section>Переименовать</q-item-section>
        </q-item>
        <q-item disable>
          <q-item-section avatar><q-icon name="drive_file_move" /></q-item-section>
          <q-item-section>Переместить</q-item-section>
        </q-item>
        <q-item disable>
          <q-item-section avatar><q-icon name="delete_outline" /></q-item-section>
          <q-item-section>Удалить</q-item-section>
        </q-item>
      </q-list>
      <q-separator class="menu-divider" />
      <div class="document-modified">
        Изменён
        {{
          new Date(document.updatedAt).toLocaleString('ru-RU', {
            dateStyle: 'short',
            timeStyle: 'short',
          })
        }}
      </div>
    </div>
  </q-menu>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { DocumentAccessLevel, type DocumentSummary } from '../../api/generated/models';
import { useWorkspace } from '../../composables/useWorkspace';

const props = defineProps<{ document: DocumentSummary }>();
const open = defineModel<boolean>({ default: false });
const emit = defineEmits<{ rename: [] }>();
const workspace = useWorkspace();
const canRename = computed(
  () =>
    (props.document.accessLevel === DocumentAccessLevel.CanEdit ||
      props.document.accessLevel === DocumentAccessLevel.FullAccess) &&
    !workspace.renamingIds.has(props.document.id) &&
    workspace.savingDocumentId.value !== props.document.id,
);
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
:global(.document-actions-menu) {
  border: 1px solid theme.token('app-border');
  border-radius: 0.625rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');
}
.document-menu-content {
  width: min(15.5rem, calc(100vw - 2rem));
  max-width: 100%;
  padding: 0.375rem;
  font-size: 0.8125rem;
}
.document-menu-content :deep(.q-item) {
  min-height: 2rem;
  padding: 0.375rem 0.5rem;
  border-radius: 0.3125rem;
}
.document-menu-content :deep(.q-item__section--avatar) {
  min-width: 1.75rem;
  padding-right: 0.5rem;
  color: theme.token('app-muted');
}
.document-menu-content :deep(.q-icon) {
  font-size: 1rem;
}
.document-menu-content :deep(.q-item--clickable:hover) {
  background: theme.token('app-surface-soft');
}
.menu-divider {
  margin: 0.375rem 0.5rem;
  background: theme.token('app-border');
}
.document-modified {
  padding: 0.375rem 0.5rem;
  color: theme.token('app-muted');
  font-size: 0.6875rem;
}
</style>
