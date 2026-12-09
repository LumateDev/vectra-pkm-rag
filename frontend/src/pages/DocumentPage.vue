<template>
  <section class="document-page" aria-labelledby="document-title">
    <p v-if="loading" role="status">Загружаем документ…</p>
    <template v-else-if="loadError">
      <p role="alert" class="error">{{ loadError }}</p>
      <q-btn flat no-caps label="Повторить" @click="loadDocument" />
    </template>
    <template v-else-if="current">
      <router-link
        v-if="parentDocument"
        class="parent-link"
        :to="{ name: 'document', params: { id: parentDocument.id } }"
        :aria-label="`К родительскому документу «${parentDocument.title}»`"
      >
        <q-icon name="arrow_upward" size="1rem" aria-hidden="true" />
        <span>{{ parentDocument.title }}</span>
      </router-link>
      <header class="document-heading">
        <h1 id="document-title">
          <button
            v-if="canEdit"
            class="document-title-button"
            :disabled="saving || workspace.renamingIds.has(id)"
            title="Переименовать документ"
            @click="renaming = true"
          >
            {{ current.details.title }}
          </button>
          <template v-else>{{ current.details.title }}</template>
          <DocumentRenameMenu v-model="renaming" :document="current.details" />
        </h1>
        <q-btn
          v-if="canEdit && !editing"
          flat
          no-caps
          icon="edit"
          label="Редактировать"
          @click="editing = true"
        />
      </header>
      <q-form v-if="editing" class="document-form" @submit="save">
        <q-input
          v-model="markdown"
          outlined
          type="textarea"
          rows="14"
          label="Текст документа"
          :readonly="saving"
        />
        <p v-if="saveError" class="error" role="alert">{{ saveError }}</p>
        <q-btn
          type="submit"
          color="primary"
          no-caps
          label="Сохранить"
          :loading="saving"
          :disable="workspace.renamingIds.has(id)"
        />
      </q-form>
      <p v-else class="document-text">{{ current.markdown || 'Документ пока пуст.' }}</p>
      <section v-if="children.length" class="child-documents" aria-label="Вложенные документы">
        <h2>Вложенные документы</h2>
        <router-link
          v-for="child in children"
          :key="child.id"
          :to="{ name: 'document', params: { id: child.id } }"
          >{{ child.title }}</router-link
        >
      </section>
    </template>
  </section>
</template>

<script setup lang="ts">
import { computed, onBeforeUnmount, ref, watch, watchEffect } from 'vue';
import { useMeta } from 'quasar';
import { getDocuments } from '../api/generated/endpoints/documents/documents';
import {
  DocumentAccessLevel,
  type DocumentResponse,
  type DocumentSummary,
} from '../api/generated/models';
import { getApiErrorMessage } from '../api/axios-instance';
import { useWorkspace } from '../composables/useWorkspace';
import { useNotify } from '../composables/useNotify';
import DocumentRenameMenu from '../components/navigation/DocumentRenameMenu.vue';

const props = defineProps<{ id: string }>();
const api = getDocuments();
const workspace = useWorkspace();
const { notifySuccess } = useNotify();
const current = ref<DocumentResponse>();
const parentDocument = ref<DocumentSummary>();
const loading = ref(false);
const saving = ref(false);
const editing = ref(false);
const renaming = ref(false);
const markdown = ref('');
const loadError = ref('');
const saveError = ref('');
const canEdit = computed(
  () =>
    current.value?.details.accessLevel === DocumentAccessLevel.CanEdit ||
    current.value?.details.accessLevel === DocumentAccessLevel.FullAccess,
);
const children = computed(() =>
  workspace.documents.items.filter((item) => item.parentDocumentId === props.id),
);
let request: AbortController | undefined;
watch(workspace.renamedDocument, (document) => {
  if (!document) return;
  if (current.value && document.id === current.value.details.id) current.value.details = document;
  if (document.id === parentDocument.value?.id) parentDocument.value = document;
});
useMeta(() => ({ title: `${current.value?.details.title ?? 'Документ'} · VectraPKM` }));

watchEffect(() => {
  workspace.documentHeader.document = current.value?.details ?? null;
  workspace.documentHeader.visibility = current.value?.details.visibility ?? 'Private';
  workspace.documentHeader.title = current.value?.details.title ?? 'Документ';
  workspace.documentHeader.status = loading.value
    ? 'Загрузка…'
    : loadError.value
      ? 'Недоступен'
      : saving.value
        ? 'Сохранение…'
        : saveError.value
          ? 'Не сохранено'
          : editing.value
            ? 'Редактирование'
            : 'Сохранено';
});
onBeforeUnmount(() => {
  request?.abort();
  if (workspace.savingDocumentId.value === props.id) workspace.savingDocumentId.value = undefined;
  workspace.documentHeader.title = '';
  workspace.documentHeader.document = null;
  workspace.documentHeader.status = '';
});

async function loadDocument() {
  request?.abort();
  const pending = new AbortController();
  request = pending;
  current.value = undefined;
  parentDocument.value = undefined;
  loading.value = true;
  loadError.value = '';
  saveError.value = '';
  editing.value = false;
  renaming.value = false;
  saving.value = false;
  try {
    const response = await api.getDocument(props.id, { signal: pending.signal });
    if (pending.signal.aborted) return;
    if (response.error || !response.data)
      throw new Error(response.error || 'Не удалось открыть документ.');
    current.value = response.data;
    markdown.value = response.data.markdown;
    workspace.selectSpace(response.data.details.workspaceId);
    workspace.saveDocument(response.data.details);
    if (response.data.details.parentDocumentId)
      void loadParentDocument(response.data.details.parentDocumentId, pending.signal);
  } catch (error) {
    if (!pending.signal.aborted) loadError.value = getApiErrorMessage(error);
  } finally {
    if (!pending.signal.aborted) loading.value = false;
  }
}

async function loadParentDocument(id: string, signal: AbortSignal) {
  try {
    const response = await api.getDocument(id, { signal });
    if (signal.aborted) return;
    if (!response.error && response.data) parentDocument.value = response.data.details;
  } catch {
    // Недоступный родитель не мешает чтению текущего документа.
  }
}
watch(
  () => props.id,
  () => void loadDocument(),
  { immediate: true },
);

async function save() {
  if (saving.value || !current.value || !canEdit.value || workspace.renamingIds.has(props.id))
    return;
  const signal = request?.signal;
  if (!signal || signal.aborted) return;
  saving.value = true;
  const documentId = props.id;
  workspace.savingDocumentId.value = documentId;
  saveError.value = '';
  try {
    const response = await api.updateDocument(
      props.id,
      { title: current.value.details.title, markdown: markdown.value },
      { signal },
    );
    if (signal?.aborted) return;
    if (response.error || !response.data)
      throw new Error(response.error || 'Не удалось сохранить документ.');
    current.value = response.data;
    markdown.value = response.data.markdown;
    workspace.saveDocument(response.data.details);
    editing.value = false;
    notifySuccess('Документ сохранён.');
  } catch (error) {
    if (!signal?.aborted) saveError.value = getApiErrorMessage(error);
  } finally {
    if (workspace.savingDocumentId.value === documentId)
      workspace.savingDocumentId.value = undefined;
    if (!signal?.aborted) saving.value = false;
  }
}
</script>

<style scoped lang="scss">
@use '../css/theme/contract' as theme;
.document-page {
  width: min(100%, 47rem);
  min-width: 0;
  overflow: auto;
}
.document-heading {
  display: flex;
  gap: 1rem;
  flex-wrap: wrap;
  align-items: center;
  justify-content: space-between;
}

.parent-link {
  display: inline-flex;
  align-items: center;
  gap: 0.375rem;
  max-width: 100%;
  margin-bottom: 1rem;
  color: theme.token('app-link');
  font-size: 0.875rem;
  text-decoration: none;

  span {
    overflow-wrap: anywhere;
  }

  &:hover {
    text-decoration: underline;
  }
}
h1 {
  margin: 0;
  font-size: clamp(1.75rem, 5vw, 2.5rem);
  line-height: 1.2;
  overflow-wrap: anywhere;
}
h2 {
  font-size: 1rem;
}
.document-title-button {
  padding: 0;
  border: 0;
  background: transparent;
  color: inherit;
  font: inherit;
  text-align: left;
  overflow-wrap: anywhere;
  cursor: text;
}
.document-title-button:focus-visible {
  outline: 2px solid theme.token('app-link');
  outline-offset: 0.25rem;
}
.document-form {
  display: grid;
  gap: 1rem;
  margin-block: 1.5rem;
}
.document-text {
  white-space: pre-wrap;
  overflow-wrap: anywhere;
  line-height: 1.65;
  margin-block: 1.5rem;
}
.error {
  color: theme.token('app-negative');
}
.child-documents {
  display: grid;
  gap: 0.5rem;
  margin-block: 2rem;
}
</style>
