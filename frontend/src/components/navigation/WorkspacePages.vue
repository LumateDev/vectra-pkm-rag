<template>
  <nav class="workspace-pages" aria-label="Документы рабочего пространства">
    <p v-if="documents.loading" class="message" role="status">Загружаем документы…</p>
    <div v-if="documents.error">
      <p class="message error" role="alert">{{ documents.error }}</p>
      <q-btn flat no-caps label="Повторить" @click="loadDocuments" />
    </div>
    <section
      v-for="section in sections"
      :key="section.visibility"
      :aria-labelledby="`documents-${section.visibility}`"
    >
      <h2 :id="`documents-${section.visibility}`">{{ section.title }}</h2>
      <ul class="document-list">
        <DocumentTreeItem
          v-for="document in roots(section.visibility)"
          :key="document.id"
          :document="document"
          :items="visibleDocuments"
          :searching="Boolean(search.trim())"
          @create-child="emit('create-child', $event)"
        />
      </ul>
      <p v-if="!roots(section.visibility).length && !documents.loading" class="message">
        {{ search.trim() ? 'Ничего не найдено.' : 'Пока нет документов.' }}
      </p>
      <q-btn
        class="add-document"
        flat
        dense
        no-caps
        icon="add"
        label="Добавить"
        :aria-label="`Добавить документ в раздел «${section.title}»`"
        :disable="!activeSpace || activeSpace.role === 'guest'"
        @click="emit('create-document', section.visibility)"
      />
    </section>
  </nav>
</template>

<script setup lang="ts">
import { computed } from 'vue';
import { DocumentVisibility } from '../../api/generated/models';
import { useWorkspace } from '../../composables/useWorkspace';
import DocumentTreeItem from './DocumentTreeItem.vue';

const props = defineProps<{ search: string }>();
const emit = defineEmits<{
  'create-document': [visibility: DocumentVisibility];
  'create-child': [id: string];
}>();
const { documents, activeSpace, loadDocuments } = useWorkspace();
const sections = [
  { title: 'Общие', visibility: DocumentVisibility.Public },
  { title: 'Личные', visibility: DocumentVisibility.Private },
];
const visibleDocuments = computed(() => {
  const query = props.search.trim().toLocaleLowerCase('ru');
  if (!query) return documents.items;
  const ids = new Set<string>();
  const byId = new Map(documents.items.map((document) => [document.id, document]));
  for (const document of documents.items) {
    if (!document.title.toLocaleLowerCase('ru').includes(query)) continue;
    let current = document;
    ids.add(current.id);
    while (current.parentDocumentId) {
      const parent = byId.get(current.parentDocumentId);
      if (!parent) break;
      ids.add(parent.id);
      current = parent;
    }
  }
  return documents.items.filter((document) => ids.has(document.id));
});
function roots(visibility: DocumentVisibility) {
  return visibleDocuments.value.filter(
    (document) => !document.parentDocumentId && document.visibility === visibility,
  );
}
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
.workspace-pages {
  flex: 1;
  min-height: 0;
  padding: 0.375rem 0.75rem 0.75rem;
  overflow: auto;
  scrollbar-width: thin;
}
section + section {
  margin-top: 1rem;
}
h2 {
  margin: 0 0 0.375rem;
  padding-inline: 0.375rem;
  color: theme.token('app-muted');
  font-size: 0.75rem;
  line-height: 1.4;
}
.message {
  margin: 0;
  padding: 0.375rem;
  color: theme.token('app-muted');
  font-size: 0.8125rem;
  overflow-wrap: anywhere;
}
.error {
  color: theme.token('app-negative');
}
.document-list {
  margin: 0;
  padding: 0;
  list-style: none;
}
.add-document {
  width: 100%;
  margin-top: 0.25rem;
  color: theme.token('app-muted');
  font-size: 0.8125rem;
  :deep(.q-btn__content) {
    justify-content: flex-start;
  }
}
</style>
