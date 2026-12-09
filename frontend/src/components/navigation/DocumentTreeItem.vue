<template>
  <li>
    <div class="document-row">
      <q-btn
        flat
        dense
        class="expand"
        :icon="expanded ? 'expand_more' : 'chevron_right'"
        size="0.8125rem"
        :disable="!children.length"
        :aria-expanded="expanded"
        :aria-controls="`children-${document.id}`"
        :aria-label="`${expanded ? 'Свернуть' : 'Развернуть'} документ «${document.title}»`"
        @click="open = !open"
      />
      <router-link :to="{ name: 'document', params: { id: document.id } }" :title="document.title">
        <q-icon name="description" size="1rem" aria-hidden="true" />
        <span>{{ document.title }}</span>
      </router-link>
      <div class="row-actions" :class="{ 'row-actions--open': menuOpen }">
        <q-btn
          flat
          dense
          icon="more_horiz"
          size="0.75rem"
          :aria-label="`Действия с документом «${document.title}»`"
        >
          <DocumentActionsMenu v-model="menuOpen" :document="document" @rename="renaming = true" />
        </q-btn>
        <q-btn
          v-if="canEdit"
          flat
          dense
          icon="add"
          size="0.75rem"
          :aria-label="`Добавить документ в «${document.title}»`"
          @click="emit('create-child', document.id)"
        />
      </div>
      <DocumentRenameMenu v-model="renaming" :document="document" />
    </div>
    <ul v-show="expanded" :id="`children-${document.id}`">
      <DocumentTreeItem
        v-for="child in children"
        :key="child.id"
        :document="child"
        :items="items"
        :searching="searching"
        @create-child="emit('create-child', $event)"
      />
    </ul>
  </li>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue';
import { useRoute } from 'vue-router';
import { DocumentAccessLevel, type DocumentSummary } from '../../api/generated/models';
import DocumentRenameMenu from './DocumentRenameMenu.vue';
import DocumentActionsMenu from './DocumentActionsMenu.vue';

const props = defineProps<{
  document: DocumentSummary;
  items: DocumentSummary[];
  searching: boolean;
}>();
const emit = defineEmits<{ 'create-child': [id: string] }>();
const route = useRoute();
const open = ref(false);
const menuOpen = ref(false);
const renaming = ref(false);
const canEdit = computed(
  () =>
    props.document.accessLevel === DocumentAccessLevel.CanEdit ||
    props.document.accessLevel === DocumentAccessLevel.FullAccess,
);
const children = computed(() =>
  props.items.filter((item) => item.parentDocumentId === props.document.id),
);
const containsActive = computed(() => {
  let current = props.items.find((item) => item.id === route.params.id);
  while (current?.parentDocumentId) {
    if (current.parentDocumentId === props.document.id) return true;
    current = props.items.find((item) => item.id === current?.parentDocumentId);
  }
  return false;
});
const expanded = computed(() => open.value || props.searching || containsActive.value);
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
ul {
  margin: 0 0 0 0.75rem;
  padding-left: 0.375rem;
  list-style: none;
  border-left: 1px solid theme.token('app-border');
}
.document-row {
  display: flex;
  align-items: center;
  min-width: 0;
}
.expand {
  color: theme.token('app-muted');
}
.row-actions {
  display: flex;
  opacity: 0;
  pointer-events: none;
}
.document-row:hover .row-actions,
.document-row:focus-within .row-actions,
.row-actions--open {
  opacity: 1;
  pointer-events: auto;
}
a {
  display: flex;
  flex: 1;
  min-width: 0;
  gap: 0.375rem;
  align-items: center;
  padding: 0.375rem;
  border-radius: 0.375rem;
  color: inherit;
  text-decoration: none;
  font-size: 0.8125rem;
  span {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
  }
  &:hover {
    background: theme.token('app-surface-soft');
  }
  &[aria-current='page'] {
    background: theme.token('app-notice');
    color: theme.token('app-link');
  }
}
@media (pointer: coarse) {
  .row-actions {
    opacity: 1;
    pointer-events: auto;
  }
  .document-row {
    min-height: 2.75rem;
  }
}
</style>
