<template>
  <q-menu
    v-model="open"
    no-parent-event
    :anchor="alignRight ? 'bottom right' : 'bottom left'"
    :self="alignRight ? 'top right' : 'top left'"
    :persistent="saving"
    @before-show="startEditing"
    @show="focusTitle"
  >
    <q-form class="rename-form" @submit="save">
      <div class="rename-row">
        <q-icon class="document-icon" name="description" size="1.125rem" aria-hidden="true" />
        <input
          ref="titleInput"
          v-model="title"
          class="title-input"
          aria-label="Название документа"
          :aria-invalid="!!error"
          :readonly="saving"
        />
        <q-spinner v-if="saving" size="1rem" aria-label="Сохранение" />
      </div>
      <p v-if="error" class="rename-error" role="alert">{{ error }}</p>
    </q-form>
  </q-menu>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import type { DocumentSummary } from '../../api/generated/models';
import { getApiErrorMessage } from '../../api/axios-instance';
import { useWorkspace } from '../../composables/useWorkspace';

const props = defineProps<{ document: DocumentSummary; alignRight?: boolean }>();
const open = defineModel<boolean>({ required: true });
const workspace = useWorkspace();
const title = ref('');
const error = ref('');
const saving = ref(false);
const titleInput = ref<HTMLInputElement>();

function startEditing() {
  title.value = props.document.title;
  error.value = '';
}

function focusTitle() {
  titleInput.value?.focus();
  titleInput.value?.select();
}

async function save() {
  if (saving.value) return;
  if (!title.value.trim()) {
    error.value = 'Укажите название документа.';
    focusTitle();
    return;
  }
  if (title.value.trim() === props.document.title) {
    open.value = false;
    return;
  }
  saving.value = true;
  error.value = '';
  try {
    await workspace.renameDocument(props.document.id, title.value.trim());
    open.value = false;
  } catch (reason) {
    error.value = getApiErrorMessage(reason);
  } finally {
    saving.value = false;
  }
}
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
.rename-form {
  width: min(24rem, calc(100vw - 2rem));
  max-width: 100%;
  padding: 0.25rem;
  border: 1px solid theme.token('app-border');
  border-radius: 0.375rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');
  font-size: 0.875rem;
}
.rename-row {
  display: flex;
  align-items: center;
  gap: 0.25rem;
}
.document-icon {
  flex-shrink: 0;
  width: 1.75rem;
  height: 1.75rem;
  color: theme.token('app-muted');
}
.title-input {
  width: 100%;
  min-width: 0;
  padding: 0.3125rem 0.5rem;
  border: 1px solid theme.token('app-border');
  border-radius: 0.25rem;
  background: theme.token('app-surface-soft');
  color: theme.token('app-text');
  font: inherit;
  line-height: 1.4;
  outline: none;
  &:focus-visible {
    border-color: theme.token('app-link');
  }
}
.rename-error {
  margin: 0.375rem 0.5rem;
  font-size: 0.75rem;
  color: theme.token('app-negative');
}
</style>
