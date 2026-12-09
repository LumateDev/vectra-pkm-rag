import { useSessionStorage } from '@vueuse/core';
import {
  computed,
  inject,
  onScopeDispose,
  provide,
  reactive,
  ref,
  watch,
  type InjectionKey,
} from 'vue';
import { getApiErrorMessage } from '../api/axios-instance';
import { getDocuments } from '../api/generated/endpoints/documents/documents';
import { getWorkspaces } from '../api/generated/endpoints/workspaces/workspaces';
import type { DocumentSummary, WorkspaceResponse } from '../api/generated/models';
import { useAuthStore } from '../stores/auth';

const workspaceKey: InjectionKey<ReturnType<typeof provideWorkspace>> = Symbol('workspace');

export function provideWorkspace() {
  const auth = useAuthStore();
  const api = getWorkspaces();
  const documentsApi = getDocuments();
  const documentHeader = reactive({
    title: '',
    status: '',
    visibility: 'Private',
    document: null as DocumentSummary | null,
  });
  const spaces = ref<WorkspaceResponse[]>([]);
  const activeSpaceId = useSessionStorage(`vectra-active-workspace:${auth.currentUser?.id}`, '');
  const activeSpace = computed(() =>
    spaces.value.find((space) => space.id === activeSpaceId.value),
  );
  const documents = reactive({ items: [] as DocumentSummary[], loading: false, error: '' });
  const renamedDocument = ref<DocumentSummary>();
  const renamingIds = reactive(new Set<string>());
  const savingDocumentId = ref<string>();
  const spacesLoading = ref(false);
  const spacesError = ref('');
  let documentRequest: AbortController | undefined;
  let spacesRequest: AbortController | undefined;

  onScopeDispose(() => {
    documentRequest?.abort();
    spacesRequest?.abort();
  });

  async function loadDocuments() {
    documentRequest?.abort();
    const id = activeSpace.value?.id;
    documents.items = [];
    documents.error = '';
    documents.loading = false;
    if (!id) return;

    const request = new AbortController();
    documentRequest = request;
    documents.loading = true;
    try {
      const response = await documentsApi.listDocuments(id, { signal: request.signal });
      if (request.signal.aborted) return;
      if (response.error || !response.data)
        throw new Error(response.error || 'Не удалось загрузить документы.');
      documents.items = response.data;
    } catch (error) {
      if (!request.signal.aborted) documents.error = getApiErrorMessage(error);
    } finally {
      if (!request.signal.aborted) documents.loading = false;
    }
  }

  async function loadSpaces() {
    spacesRequest?.abort();
    const request = new AbortController();
    spacesRequest = request;
    spacesLoading.value = true;
    spacesError.value = '';
    try {
      const response = await api.listWorkspaces({ signal: request.signal });
      if (request.signal.aborted) return;
      if (response.error || !response.data)
        throw new Error(response.error || 'Не удалось загрузить пространства.');
      spaces.value = response.data;
      if (!activeSpace.value) activeSpaceId.value = spaces.value[0]?.id ?? '';
    } catch (error) {
      if (!request.signal.aborted) spacesError.value = getApiErrorMessage(error);
    } finally {
      if (!request.signal.aborted) spacesLoading.value = false;
    }
  }

  async function createSpace(name: string) {
    const response = await api.createWorkspace({ name });
    if (response.error || !response.data)
      throw new Error(response.error || 'Не удалось создать пространство.');
    spaces.value.unshift(response.data);
    activeSpaceId.value = response.data.id;
    return response.data.id;
  }

  function selectSpace(id: string) {
    activeSpaceId.value = id;
  }

  async function renameSpace(id: string, name: string) {
    const response = await api.renameWorkspace(id, { name });
    if (response.error || !response.data)
      throw new Error(response.error || 'Не удалось переименовать пространство.');
    const index = spaces.value.findIndex((space) => space.id === id);
    if (index !== -1) spaces.value.splice(index, 1, response.data);
  }

  function saveDocument(document: DocumentSummary) {
    if (document.workspaceId !== activeSpace.value?.id) return;
    // Запрос списка мог начаться до сохранения и вернуть устаревшие данные.
    if (documents.loading) {
      void loadDocuments();
      return;
    }
    const position = documents.items.findIndex((item) => item.id === document.id);
    if (position === -1) documents.items.push(document);
    else documents.items.splice(position, 1, document);
  }

  async function renameDocument(id: string, title: string) {
    if (renamingIds.has(id) || savingDocumentId.value === id)
      throw new Error('Дождитесь сохранения документа.');
    renamingIds.add(id);
    try {
      const response = await documentsApi.renameDocument(id, { title });
      if (response.error || !response.data)
        throw new Error(response.error || 'Не удалось переименовать документ.');
      renamedDocument.value = response.data;
      saveDocument(response.data);
    } finally {
      renamingIds.delete(id);
    }
  }

  watch(
    () => activeSpace.value?.id,
    () => void loadDocuments(),
  );

  const workspace = {
    documentHeader,
    spaces,
    activeSpace,
    documents,
    spacesLoading,
    spacesError,
    loadSpaces,
    loadDocuments,
    createSpace,
    renameSpace,
    selectSpace,
    saveDocument,
    renameDocument,
    renamedDocument,
    renamingIds,
    savingDocumentId,
  };
  provide(workspaceKey, workspace);
  return workspace;
}

export function useWorkspace() {
  const workspace = inject(workspaceKey);
  if (!workspace) throw new Error('Рабочая область недоступна.');
  return workspace;
}
