import { computed, onBeforeUnmount, ref, watch, watchEffect, type Ref } from 'vue';
import { getDocuments } from '../api/generated/endpoints/documents/documents';
import { DocumentAccessLevel, type DocumentResponse } from '../api/generated/models';
import { getApiErrorMessage } from '../api/axios-instance';
import { useWorkspace } from './useWorkspace';

/** Загрузка и автосохранение документа. Черновик независим от состояния редактора. */
export function useDocument(id: Ref<string>) {
  const api = getDocuments();
  const workspace = useWorkspace();
  const current = ref<DocumentResponse>();
  const title = ref('');
  const markdown = ref('');
  const savedTitle = ref('');
  const savedMarkdown = ref('');
  const loading = ref(false);
  const saving = ref(false);
  const loadError = ref('');
  const saveError = ref('');
  const dirty = computed(
    () => markdown.value !== savedMarkdown.value || title.value.trim() !== savedTitle.value,
  );
  const canEdit = computed(
    () =>
      current.value?.details.accessLevel === DocumentAccessLevel.CanEdit ||
      current.value?.details.accessLevel === DocumentAccessLevel.FullAccess,
  );
  const children = computed(() =>
    workspace.documents.items.filter((item) => item.parentDocumentId === id.value),
  );
  let request: AbortController | undefined;
  let pendingSave: Promise<void> | undefined;
  let autosaveTimer: ReturnType<typeof setTimeout> | undefined;

  function scheduleSave() {
    clearTimeout(autosaveTimer);
    if (dirty.value && canEdit.value && !loading.value && !workspace.renamingIds.has(id.value))
      autosaveTimer = setTimeout(() => void save(), 1000);
  }
  watch([markdown, title], () => {
    saveError.value = '';
    scheduleSave();
  });
  watch(
    () => workspace.renamingIds.has(id.value),
    (busy) => {
      if (!busy) scheduleSave();
    },
  );
  watch(workspace.renamedDocument, (document) => {
    if (!document || !current.value || current.value.details.id !== document.id) return;
    current.value.details = document;
    title.value = document.title;
    savedTitle.value = document.title;
  });
  watchEffect(() => {
    const displayTitle = title.value.trim() || 'Без названия';
    workspace.documentHeader.document = current.value
      ? { ...current.value.details, title: displayTitle }
      : null;
    workspace.documentHeader.visibility = current.value?.details.visibility ?? 'Private';
    workspace.documentHeader.title = current.value ? displayTitle : 'Документ';
  });

  async function load() {
    clearTimeout(autosaveTimer);
    request?.abort();
    if (workspace.savingDocumentId.value === current.value?.details.id)
      workspace.savingDocumentId.value = undefined;
    pendingSave = undefined;
    const pending = new AbortController();
    request = pending;
    current.value = undefined;
    title.value = '';
    savedTitle.value = '';
    markdown.value = '';
    savedMarkdown.value = '';
    loading.value = true;
    loadError.value = '';
    saveError.value = '';
    saving.value = false;
    try {
      const response = await api.getDocument(id.value, { signal: pending.signal });
      if (pending.signal.aborted) return;
      if (response.error || !response.data)
        throw new Error(response.error || 'Не удалось открыть документ.');
      current.value = response.data;
      title.value = response.data.details.title;
      savedTitle.value = response.data.details.title;
      markdown.value = response.data.markdown;
      savedMarkdown.value = response.data.markdown;
      workspace.selectSpace(response.data.details.workspaceId);
      workspace.saveDocument(response.data.details);
    } catch (reason) {
      if (!pending.signal.aborted) loadError.value = getApiErrorMessage(reason);
    } finally {
      if (!pending.signal.aborted) loading.value = false;
    }
  }

  function save(): Promise<void> {
    clearTimeout(autosaveTimer);
    // Ctrl+S во время запроса ждёт его и сохраняет более свежий черновик.
    if (pendingSave) return pendingSave.then(() => (saveError.value ? undefined : save()));
    const signal = request?.signal;
    if (
      !dirty.value ||
      !current.value ||
      !canEdit.value ||
      !signal ||
      signal.aborted ||
      workspace.renamingIds.has(id.value)
    )
      return Promise.resolve();
    if (!title.value.trim()) {
      saveError.value = 'Укажите название документа.';
      return Promise.resolve();
    }
    const documentId = id.value;
    const snapshot = { title: title.value.trim(), markdown: markdown.value };
    saving.value = true;
    saveError.value = '';
    workspace.savingDocumentId.value = documentId;
    const operation = persist(documentId, snapshot, signal).finally(() => {
      if (pendingSave === operation) {
        pendingSave = undefined;
        if (workspace.savingDocumentId.value === documentId)
          workspace.savingDocumentId.value = undefined;
      }
      if (!signal.aborted) {
        saving.value = false;
        if (!saveError.value) scheduleSave();
      }
    });
    pendingSave = operation;
    return operation;
  }

  async function persist(
    documentId: string,
    snapshot: { title: string; markdown: string },
    signal: AbortSignal,
  ) {
    try {
      const response = await api.updateDocument(documentId, snapshot, { signal });
      if (signal.aborted) return;
      if (response.error || !response.data)
        throw new Error(response.error || 'Не удалось сохранить документ.');
      current.value = response.data;
      // Ответ относится к снимку. Более свежий ввод остаётся в черновике.
      savedTitle.value = snapshot.title;
      savedMarkdown.value = snapshot.markdown;
      workspace.saveDocument(response.data.details);
    } catch (reason) {
      if (!signal.aborted) saveError.value = getApiErrorMessage(reason);
    }
  }

  watch(id, () => void load(), { immediate: true });
  onBeforeUnmount(() => {
    clearTimeout(autosaveTimer);
    request?.abort();
    workspace.documentHeader.document = null;
    workspace.documentHeader.title = '';
  });
  return {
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
  };
}
