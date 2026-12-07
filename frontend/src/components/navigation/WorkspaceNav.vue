<template>
  <q-drawer
    id="workspace-sidebar"
    v-model="isOpen"
    :breakpoint="breakpoint"
    :width="272"
    aria-label="Боковая панель"
  >
    <div class="sidebar">
      <header class="sidebar-header">
        <q-btn
          flat
          round
          icon="menu_open"
          size="0.875rem"
          aria-label="Свернуть боковую панель"
          @click="isOpen = false"
        />
        <router-link :to="{ name: 'workspace' }" aria-label="Vectra PKM — рабочее пространство">
          <AppBrand />
        </router-link>
      </header>

      <div class="sidebar-actions">
        <q-input
          v-model="search"
          outlined
          dense
          @keydown.esc.prevent.stop="resetSearch"
          type="search"
          aria-label="Поиск документов"
          placeholder="Поиск"
          class="sidebar-search"
        >
          <template #prepend>
            <q-icon name="search" size="1.125rem" />
          </template>
          <template v-if="search" #append>
            <q-btn
              flat
              round
              dense
              icon="close"
              size="0.75rem"
              aria-label="Очистить поиск"
              @click="resetSearch"
            />
          </template>
        </q-input>
      </div>

      <WorkspacePages
        :search="search ?? ''"
        @create-document="startCreate"
        @create-child="startChild"
      />

      <footer class="sidebar-footer">
        <WorkspaceMenu />
        <q-btn flat round icon="notifications_none" size="0.875rem" aria-label="Уведомления">
          <q-menu
            class="workspace-notifications-menu"
            anchor="top right"
            self="bottom right"
            :offset="[0, 6]"
          >
            <p class="notifications-empty">Нет новых уведомлений.</p>
          </q-menu>
        </q-btn>
      </footer>
    </div>
  </q-drawer>

  <q-dialog
    v-model="createOpen"
    :persistent="isCreating"
    aria-labelledby="new-page-heading"
    @hide="resetCreateForm"
  >
    <q-card class="create-dialog">
      <q-card-section>
        <h2 id="new-page-heading">Новый документ</h2>
      </q-card-section>
      <q-card-section>
        <q-form class="create-form" @submit="createPage">
          <q-input
            v-model="pageName"
            autofocus
            outlined
            label="Заголовок документа"
            :readonly="isCreating"
            @update:model-value="createError = ''"
          />
          <p v-if="createError" class="create-error" role="alert">{{ createError }}</p>
          <div class="create-actions">
            <q-btn v-close-popup flat no-caps label="Отмена" :disable="isCreating" />
            <q-btn
              type="submit"
              color="primary"
              no-caps
              label="Создать"
              :loading="isCreating"
              :disable="!pageName.trim()"
            />
          </div>
        </q-form>
      </q-card-section>
    </q-card>
  </q-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue';
import { useRouter } from 'vue-router';
import { getApiErrorMessage } from '../../api/axios-instance';
import { getDocuments } from '../../api/generated/endpoints/documents/documents';
import type { DocumentVisibility } from '../../api/generated/models';
import { useWorkspace } from '../../composables/useWorkspace';
import AppBrand from '../AppBrand.vue';
import WorkspaceMenu from './WorkspaceMenu.vue';
import WorkspacePages from './WorkspacePages.vue';

defineProps<{ breakpoint: number }>();
const isOpen = defineModel<boolean>({ required: true });
const { activeSpace, saveDocument } = useWorkspace();
const router = useRouter();
const api = getDocuments();
const search = ref<string | null>('');
function resetSearch() {
  search.value = '';
}
const createOpen = ref(false);
const visibility = ref<DocumentVisibility | null>(null);
const parentId = ref<string | null>(null);
function startCreate(value: DocumentVisibility) {
  visibility.value = value;
  parentId.value = null;
  createOpen.value = true;
}
function startChild(id: string) {
  visibility.value = null;
  parentId.value = id;
  createOpen.value = true;
}
const pageName = ref('');
const createError = ref('');
const isCreating = ref(false);
watch(activeSpace, () => {
  search.value = '';
});

function resetCreateForm() {
  pageName.value = '';
  createError.value = '';
}

async function createPage() {
  const name = pageName.value.trim();
  if (!name || isCreating.value) return;
  const spaceId = activeSpace.value?.id;
  if (!spaceId) return;

  isCreating.value = true;
  createError.value = '';
  try {
    const response = await api.createDocument(spaceId, {
      title: name,
      markdown: '',
      parentDocumentId: parentId.value,
      ...(visibility.value !== null ? { visibility: visibility.value } : {}),
    });
    if (response.error || !response.data)
      throw new Error(response.error || 'Не удалось создать документ.');

    saveDocument(response.data.details);
    createOpen.value = false;
    search.value = '';
    await router.push({ name: 'document', params: { id: response.data.details.id } });
  } catch (error) {
    createError.value = getApiErrorMessage(error);
  } finally {
    isCreating.value = false;
  }
}
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;

.sidebar {
  display: flex;
  flex-direction: column;
  height: 100%;
  padding: var(--workspace-safe-top, 0px) 0 var(--workspace-safe-bottom, 0px)
    var(--workspace-safe-left, 0px);
  background: theme.token('app-background');
  border-inline-end: 1px solid theme.token('app-border');
  color: theme.token('app-text');
}

.sidebar-header,
.sidebar-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.375rem;
  padding: 0.5rem 0.75rem;
}

.sidebar-header a {
  border-radius: 0.375rem;
  text-decoration: none;
}

.sidebar-header .q-btn,
.sidebar-footer > .q-btn {
  min-width: 2.75rem;
  min-height: 2.75rem;
}

.sidebar-actions {
  display: grid;
  gap: 0.375rem;
  padding: 0 0.75rem 0.625rem;
}

.sidebar-search :deep(.q-field__control::before),
.sidebar-search :deep(.q-field__control:hover::before) {
  border-color: theme.token('app-border');
}

:global(.workspace-notifications-menu) {
  border: 1px solid theme.token('app-border');
  border-radius: 0.625rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');
}

.sidebar-footer {
  border-top: 1px solid theme.token('app-border');
}

.sidebar-footer > :first-child {
  flex: 1;
}

.notifications-empty {
  margin: 0;
  padding: 0.875rem;
  background: theme.token('app-surface');
  color: theme.token('app-muted');
}

.create-dialog {
  width: 25rem;
  border: 1px solid theme.token('app-border');
  border-radius: 0.875rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');

  h2 {
    margin: 0;
    font-size: 1.25rem;
    line-height: 1.25;
  }
}

.create-form {
  display: grid;
  gap: 0.75rem;
}

.create-actions {
  display: flex;
  flex-wrap: wrap;
  justify-content: flex-end;
  gap: 0.5rem;
}

.create-error {
  margin: 0;
  color: theme.token('app-negative');
}
</style>
