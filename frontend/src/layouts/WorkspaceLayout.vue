<template>
  <q-layout
    container
    view="lHh Lpr fff"
    class="workspace"
    :class="{ 'workspace--capacitor': isCapacitor }"
  >
    <q-header class="workspace-header">
      <q-toolbar class="workspace-toolbar">
        <q-btn
          class="workspace-menu"
          v-if="!navigationOpen"
          flat
          round
          icon="menu"
          size="0.875rem"
          aria-controls="workspace-sidebar"
          :aria-expanded="navigationOpen"
          :aria-label="navigationOpen ? 'Закрыть меню' : 'Открыть меню'"
          @click="navigationOpen = !navigationOpen"
        />
        <div class="document-heading">
          <DocumentBreadcrumbs
            v-if="documentHeader.document"
            :document="documentHeader.document"
            :documents="documents.items"
          />
          <span
            v-else
            class="document-name"
            :title="documentHeader.title || activeSpace?.name || 'Рабочее пространство'"
            >{{ documentHeader.title || activeSpace?.name || 'Рабочее пространство' }}</span
          >
          <span v-if="documentHeader.title" class="document-state">
            <q-icon
              :name="documentHeader.visibility === 'Public' ? 'group' : 'lock_outline'"
              size="0.875rem"
              :aria-label="
                documentHeader.visibility === 'Public' ? 'Общий доступ' : 'Личный доступ'
              "
            />
            <span>{{ documentHeader.visibility === 'Public' ? 'Общий' : 'Личный' }}</span>
          </span>
        </div>
        <div
          v-if="documentHeader.title"
          class="document-actions"
          aria-label="Действия с документом"
        >
          <DocumentModifiedAt
            v-if="documentHeader.document"
            :updated-at="documentHeader.document.updatedAt"
          />
          <q-btn
            flat
            dense
            no-caps
            icon="ios_share"
            size="0.8125rem"
            aria-label="Поделиться"
            disable
          >
            <span class="share-label">Поделиться</span>
          </q-btn>
          <q-btn
            flat
            round
            dense
            icon="star_border"
            size="0.875rem"
            aria-label="Добавить в избранное"
            disable
          />
          <q-btn
            flat
            round
            dense
            icon="more_horiz"
            size="0.875rem"
            aria-label="Другие действия"
            :disable="!documentHeader.document"
          >
            <DocumentActionsMenu
              v-if="documentHeader.document"
              :document="documentHeader.document"
              @rename="renaming = true"
            />
          </q-btn>
          <DocumentRenameMenu
            v-if="documentHeader.document"
            v-model="renaming"
            :document="documentHeader.document"
            align-right
          />
        </div>
      </q-toolbar>
    </q-header>

    <WorkspaceNav v-model="navigationOpen" :breakpoint="drawerBreakpoint" />

    <q-page-container class="workspace-container">
      <main ref="main" class="workspace-main">
        <router-view />
      </main>
    </q-page-container>
  </q-layout>
</template>

<script setup lang="ts">
import { useQuasar } from 'quasar';
import { computed, onMounted, ref, watch } from 'vue';
import { useRoute } from 'vue-router';
import WorkspaceNav from '../components/navigation/WorkspaceNav.vue';
import DocumentBreadcrumbs from '../components/navigation/DocumentBreadcrumbs.vue';
import DocumentActionsMenu from '../components/navigation/DocumentActionsMenu.vue';
import DocumentRenameMenu from '../components/navigation/DocumentRenameMenu.vue';
import DocumentModifiedAt from '../components/document/DocumentModifiedAt.vue';
import { provideWorkspace } from '../composables/useWorkspace';

const { documentHeader, activeSpace, documents, loadSpaces } = provideWorkspace();
const route = useRoute();
const $q = useQuasar();
const isCapacitor = computed(() => $q.platform.is.capacitor);
const drawerBreakpoint = 599;
const navigationOpen = ref($q.screen.width > drawerBreakpoint);
const main = ref<HTMLElement>();
const renaming = ref(false);

onMounted(loadSpaces);
watch(
  () => route.path,
  () => {
    renaming.value = false;
    main.value?.scrollTo(0, 0);
  },
  { flush: 'post' },
);
</script>

<style scoped lang="scss">
@use '../css/theme/contract' as theme;

.workspace {
  height: 100dvh;
  background: theme.token('app-surface');
}

.workspace--capacitor {
  --workspace-safe-top: var(--safe-area-inset-top, env(safe-area-inset-top, 0px));
  --workspace-safe-bottom: var(--safe-area-inset-bottom, env(safe-area-inset-bottom, 0px));
  --workspace-safe-left: var(--safe-area-inset-left, env(safe-area-inset-left, 0px));
  --workspace-safe-right: var(--safe-area-inset-right, env(safe-area-inset-right, 0px));
}

.workspace-header {
  background: theme.token('app-surface');
  color: theme.token('app-text');
}

.workspace-toolbar {
  min-height: 2.75rem;
  gap: 0.5rem;
  padding: var(--workspace-safe-top, 0px) calc(0.75rem + var(--workspace-safe-right, 0px)) 0
    calc(0.75rem + var(--workspace-safe-left, 0px));
}

.workspace-menu {
  min-width: 2.75rem;
  min-height: 2.75rem;
}

.document-heading {
  display: flex;
  align-items: center;
  flex: 1;
  min-width: 0;
  gap: 0.75rem;
  font-size: 0.8125rem;
}

.document-name {
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.document-state,
.document-actions {
  display: flex;
  flex-shrink: 0;
  align-items: center;
  gap: 0.375rem;
}

.document-state {
  color: theme.token('app-muted');
  font-size: 0.75rem;
}

.share-label {
  margin-inline-start: 0.375rem;
}

@media (max-width: 599px) {
  .document-heading {
    align-items: flex-start;
    flex-direction: column;
    gap: 0;
  }
  .document-name {
    max-width: 100%;
  }
  .document-state {
    font-size: 0.6875rem;
  }
  .share-label {
    display: none;
  }
}

.workspace-container {
  height: 100%;
}

.workspace-main {
  display: grid;
  grid-template-rows: minmax(0, 1fr);
  justify-items: center;
  height: 100%;
  min-width: 0;
  overflow: auto;
  padding: clamp(0.75rem, 3vw, 2rem);
  padding-left: calc(clamp(0.75rem, 3vw, 2rem) + var(--workspace-safe-left, 0px));
  padding-right: calc(clamp(0.75rem, 3vw, 2rem) + var(--workspace-safe-right, 0px));
  padding-bottom: calc(clamp(0.75rem, 3vw, 2rem) + var(--workspace-safe-bottom, 0px));
}
</style>
