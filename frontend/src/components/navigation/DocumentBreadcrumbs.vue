<template>
  <nav class="document-breadcrumbs" aria-label="Путь документа">
    <ol>
      <li v-for="(crumb, index) in visibleTrail" :key="crumb?.id ?? 'collapsed'">
        <span v-if="index" class="separator" aria-hidden="true">/</span>
        <template v-if="crumb?.id === document.id">
          <button
            v-if="canEdit"
            type="button"
            class="crumb-title current-document current-document-button"
            :title="document.title"
            aria-current="page"
            :disabled="busy"
            @click="renaming = true"
          >
            {{ document.title }}
          </button>
          <span
            v-else
            class="crumb-title current-document"
            :title="document.title"
            aria-current="page"
            >{{ document.title }}</span
          >
          <DocumentRenameMenu v-model="renaming" :document="document" />
        </template>
        <router-link
          v-else-if="crumb"
          class="crumb-title"
          :to="{ name: 'document', params: { id: crumb.id } }"
          :title="crumb.title"
          >{{ crumb.title }}</router-link
        >
        <q-btn
          v-else
          class="collapsed-trail"
          flat
          dense
          no-caps
          label="…"
          size="0.8125rem"
          aria-label="Показать промежуточные документы"
        >
          <q-menu class="document-ancestors-menu">
            <q-list>
              <q-item
                v-for="ancestor in hiddenAncestors"
                :key="ancestor.id"
                v-close-popup
                clickable
                :to="{ name: 'document', params: { id: ancestor.id } }"
              >
                <q-item-section>{{ ancestor.title }}</q-item-section>
              </q-item>
            </q-list>
          </q-menu>
        </q-btn>
      </li>
    </ol>
  </nav>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue';
import { DocumentAccessLevel, type DocumentSummary } from '../../api/generated/models';
import { useWorkspace } from '../../composables/useWorkspace';
import DocumentRenameMenu from './DocumentRenameMenu.vue';

const props = defineProps<{ document: DocumentSummary; documents: DocumentSummary[] }>();
const workspace = useWorkspace();
const renaming = ref(false);
const canEdit = computed(
  () =>
    props.document.accessLevel === DocumentAccessLevel.CanEdit ||
    props.document.accessLevel === DocumentAccessLevel.FullAccess,
);
const busy = computed(
  () =>
    workspace.renamingIds.has(props.document.id) ||
    workspace.savingDocumentId.value === props.document.id,
);
watch(
  () => props.document.id,
  () => {
    renaming.value = false;
  },
);

const trail = computed(() => {
  const byId = new Map(props.documents.map((document) => [document.id, document]));
  const ancestors: DocumentSummary[] = [];
  const visited = new Set<string>();
  let current: DocumentSummary | undefined = props.document;

  while (current && !visited.has(current.id)) {
    ancestors.unshift(current);
    visited.add(current.id);
    current = current.parentDocumentId ? byId.get(current.parentDocumentId) : undefined;
  }
  return ancestors;
});

const visibleTrail = computed(() => {
  if (trail.value.length <= 3) return trail.value;
  return [trail.value[0]!, null, trail.value.at(-2)!, props.document];
});
const hiddenAncestors = computed(() => trail.value.slice(1, -2));
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;

.document-breadcrumbs {
  flex: 1;
  min-width: 0;
  max-width: 100%;
}

ol,
li {
  display: flex;
  align-items: center;
  min-width: 0;
}

ol {
  margin: 0;
  padding: 0;
  list-style: none;
}

li {
  flex: 0 1 auto;
  gap: 0.5rem;

  & + li {
    margin-inline-start: 0.5rem;
  }

  &:last-child {
    flex: 1 1 auto;
  }
}

.separator {
  flex-shrink: 0;
  color: theme.token('app-muted');
}

.crumb-title {
  min-width: 0;
  max-width: 12rem;
  padding-block: 0.375rem;
  overflow: hidden;
  color: theme.token('app-text');
  text-decoration: none;
  text-overflow: ellipsis;
  white-space: nowrap;
  border-radius: 0.25rem;

  &:hover {
    text-decoration: underline;
  }
}

.current-document {
  max-width: 18rem;
}
.current-document-button {
  padding-inline: 0;
  border: 0;
  background: transparent;
  font: inherit;
  text-align: left;
  cursor: text;
}

.collapsed-trail {
  min-width: 1.5rem;
  flex-shrink: 0;
  color: theme.token('app-muted');
}

:global(.document-ancestors-menu) {
  max-width: min(24rem, calc(100vw - 1rem));
  border: 1px solid theme.token('app-border');
  border-radius: 0.5rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');
  font-size: 0.8125rem;
}

:global(.document-ancestors-menu .q-item__section) {
  overflow-wrap: anywhere;
}
</style>
