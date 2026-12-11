<template>
  <section class="document-page" aria-labelledby="document-title">
    <div v-if="loading" class="document-loading" role="status">
      <q-spinner size="1.5rem" /> Загружаем документ…
    </div>
    <div v-else-if="loadError" class="document-error" role="alert">
      <p>{{ loadError }}</p>
      <q-btn flat no-caps label="Повторить" @click="load" />
    </div>
    <template v-else-if="current">
      <header class="document-heading">
        <DocumentTitle
          v-model="title"
          :editable="canEdit"
          :busy="workspace.renamingIds.has(id)"
          @focus-content="documentEditor?.focus()"
        />
      </header>
      <p v-if="!canEdit" class="read-only">Только чтение</p>
      <div v-if="saveError" class="save-error" role="alert">
        <q-icon name="error_outline" size="1rem" /><span>{{ saveError }}</span
        ><q-btn flat dense no-caps label="Повторить" :loading="saving" @click="save" />
      </div>
      <DocumentEditor
        :key="current.details.id"
        ref="documentEditor"
        v-model="markdown"
        :editable="canEdit"
        @headings="headings = $event"
      />
      <section v-if="children.length" class="child-documents" aria-label="Вложенные документы">
        <h2>Вложенные документы</h2>
        <router-link
          v-for="child in children"
          :key="child.id"
          :to="{ name: 'document', params: { id: child.id } }"
          ><q-icon name="description" size="1rem" />{{ child.title
          }}<q-icon name="north_east" size="0.875rem"
        /></router-link>
      </section>
      <DocumentOutline :headings="headings" @navigate="documentEditor?.scrollToHeading($event)" />
    </template>
  </section>
</template>

<script setup lang="ts">
import { ref, toRef, watch } from 'vue';
import { useMeta } from 'quasar';
import { onBeforeRouteLeave, onBeforeRouteUpdate } from 'vue-router';
import { useEventListener } from '@vueuse/core';
import { useWorkspace } from '../composables/useWorkspace';
import { useDocument } from '../composables/useDocument';
import DocumentEditor from '../components/document/DocumentEditor.vue';
import DocumentOutline from '../components/document/DocumentOutline.vue';
import DocumentTitle from '../components/document/DocumentTitle.vue';
import type { DocumentHeading } from '../components/document/editor/types';

const props = defineProps<{ id: string }>();
const workspace = useWorkspace();
const {
  current,
  title,
  markdown,
  loading,
  saving,
  loadError,
  saveError,
  dirty,
  canEdit,
  children,
  load,
  save,
} = useDocument(toRef(props, 'id'));
const headings = ref<DocumentHeading[]>([]);
const documentEditor = ref<InstanceType<typeof DocumentEditor>>();
useMeta(() => ({ title: `${title.value || 'Документ'} · VectraPKM` }));
watch(
  () => props.id,
  () => {
    headings.value = [];
  },
);
async function confirmLeave() {
  await save();
  if (dirty.value && !saveError.value) await save();
  return (
    !dirty.value || window.confirm('В документе есть несохранённые изменения. Покинуть страницу?')
  );
}
useEventListener(window, 'keydown', (event) => {
  if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 's') {
    event.preventDefault();
    void save();
  }
});
onBeforeRouteLeave(confirmLeave);
onBeforeRouteUpdate(confirmLeave);
useEventListener(window, 'beforeunload', (event) => {
  if (dirty.value) event.preventDefault();
});
</script>

<style scoped lang="scss">
@use '../css/theme/contract' as theme;
.document-page {
  width: min(100%, 47rem);
  min-width: 0;
  padding-block: 0.75rem 4rem;
  padding-inline: 1.5rem;
}
.document-heading {
  margin-bottom: 1.25rem;
}
.read-only {
  color: theme.token('app-muted');
  font-size: 0.75rem;
}
.document-loading {
  display: flex;
  align-items: center;
  gap: 0.75rem;
  color: theme.token('app-muted');
  font-size: 0.875rem;
}
.document-error,
.save-error {
  color: theme.token('app-negative');
  font-size: 0.875rem;
}
.save-error {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  margin-bottom: 1rem;
}
.child-documents {
  display: grid;
  gap: 0.375rem;
  padding-top: 1.5rem;
  border-top: 1px solid theme.token('app-border');
}
.child-documents h2 {
  margin: 0 0 0.75rem;
  font-size: 0.75rem;
  font-weight: 500;
  color: theme.token('app-muted');
}
.child-documents a {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.625rem 0.5rem;
  border-radius: 0.375rem;
  color: theme.token('app-text');
  text-decoration: none;
  font-size: 0.875rem;
  overflow-wrap: anywhere;
}
.child-documents a:hover {
  background: theme.token('app-surface-soft');
}
.child-documents a > :last-child {
  margin-left: auto;
  color: theme.token('app-muted');
}
@media (max-width: 599px) {
  .document-page {
    padding: 1rem 0.25rem 4rem;
  }
  .document-heading {
    margin-bottom: 1.5rem;
  }
}
</style>
