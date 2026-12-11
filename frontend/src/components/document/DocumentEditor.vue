<template>
  <div ref="surface" class="document-editor">
    <div v-if="editable && editor" class="editor-tools" aria-label="Форматирование текста">
      <q-btn
        flat
        round
        dense
        icon="undo"
        size="0.8125rem"
        aria-label="Отменить ввод"
        :disable="!canUndo"
        @click="editor.chain().focus().undo().run()"
      />
      <q-btn
        flat
        round
        dense
        icon="redo"
        size="0.8125rem"
        aria-label="Повторить ввод"
        :disable="!canRedo"
        @click="editor.chain().focus().redo().run()"
      />
      <span class="tools-divider" />
      <q-btn
        flat
        round
        dense
        icon="format_bold"
        size="0.8125rem"
        aria-label="Полужирный"
        @click="editor.chain().focus().toggleBold().run()"
      />
      <q-btn
        flat
        round
        dense
        icon="format_italic"
        size="0.8125rem"
        aria-label="Курсив"
        @click="editor.chain().focus().toggleItalic().run()"
      />
      <q-btn
        flat
        round
        dense
        icon="code"
        size="0.8125rem"
        aria-label="Код в строке"
        @click="editor.chain().focus().toggleCode().run()"
      />
    </div>
    <EditorContent v-if="editor" :editor="editor" />
    <Teleport to="body">
      <div
        v-if="slash"
        ref="commandMenu"
        class="block-menu"
        :style="menuPosition"
        role="listbox"
        aria-label="Выбор блока"
        @mousedown.prevent
      >
        <div class="block-menu-heading">Добавить блок</div>
        <button
          v-for="(command, index) in commands"
          :key="command.id"
          type="button"
          class="block-command"
          :class="{ 'is-selected': index === selectedCommand }"
          role="option"
          :aria-selected="index === selectedCommand"
          @click="applyCommand(command)"
        >
          <q-icon :name="command.icon" size="1.125rem" />
          <span>{{ command.label }}</span
          ><span class="command-hint">{{ command.hint }}</span>
        </button>
        <p v-if="!commands.length" class="commands-empty">Ничего не найдено</p>
        <button class="close-commands" type="button" @click="closeCommands">
          Закрыть <kbd>Esc</kbd>
        </button>
      </div>
    </Teleport>
  </div>
</template>

<script setup lang="ts">
import { computed, nextTick, ref, toRef, watch } from 'vue';
import { useEventListener } from '@vueuse/core';
import { EditorContent } from '@tiptap/vue-3';
import { useDocumentEditor } from './editor/useDocumentEditor';
import type { DocumentHeading } from './editor/types';

const props = defineProps<{ editable: boolean }>();
const markdown = defineModel<string>({ required: true });
const emit = defineEmits<{ headings: [headings: DocumentHeading[]] }>();
const surface = ref<HTMLElement>();
const commandMenu = ref<HTMLElement>();
const {
  editor,
  slash,
  commands,
  selectedCommand,
  canUndo,
  canRedo,
  closeCommands,
  applyCommand,
  scrollToHeading,
  updateMenuPosition,
} = useDocumentEditor(markdown, toRef(props, 'editable'), (value) => emit('headings', value));
const menuPosition = computed(() => ({
  left: `clamp(0.75rem, ${slash.value?.left ?? 0}px, max(0.75rem, calc(100vw - 18rem - 0.75rem)))`,
  top: `clamp(0.75rem, ${slash.value?.top ?? 0}px, max(0.75rem, calc(100dvh - 19rem - 0.75rem)))`,
}));
useEventListener(document, 'pointerdown', (event) => {
  const target = event.target as Node;
  if (!surface.value?.contains(target) && !commandMenu.value?.contains(target)) closeCommands();
});
useEventListener(window, 'resize', closeCommands);
useEventListener(
  window,
  'scroll',
  (event) => {
    if (event.target instanceof Node && !commandMenu.value?.contains(event.target))
      updateMenuPosition();
  },
  { capture: true, passive: true },
);
watch(selectedCommand, async () => {
  await nextTick();
  commandMenu.value?.querySelector('.is-selected')?.scrollIntoView({ block: 'nearest' });
});
defineExpose({ scrollToHeading, focus: () => editor.value?.commands.focus('start') });
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
.document-editor {
  position: relative;
  min-width: 0;
}
.editor-tools {
  display: flex;
  align-items: center;
  gap: 0.125rem;
  margin-bottom: 1.25rem;
  color: theme.token('app-muted');
}
.tools-divider {
  height: 1rem;
  border-inline-start: 1px solid theme.token('app-border');
  margin-inline: 0.375rem;
}
:deep(.document-prose) {
  min-height: 22rem;
  padding-bottom: 5rem;
  outline: none;
  font-size: 1rem;
  line-height: 1.75;
  overflow-wrap: anywhere;
  caret-color: theme.token('app-text');
}
:deep(.document-prose > :first-child) {
  margin-top: 0;
}
:deep(.document-prose p) {
  margin: 0.5rem 0;
}
:deep(.document-prose h1),
:deep(.document-prose h2),
:deep(.document-prose h3),
:deep(.document-prose h4),
:deep(.document-prose h5),
:deep(.document-prose h6) {
  font-weight: 650;
  line-height: 1.3;
  margin: 2rem 0 0.75rem;
  scroll-margin-top: 2rem;
}
:deep(.document-prose h1) {
  font-size: 1.875rem;
}
:deep(.document-prose h2) {
  font-size: 1.5rem;
}
:deep(.document-prose h3) {
  font-size: 1.25rem;
}
:deep(.document-prose h4),
:deep(.document-prose h5),
:deep(.document-prose h6) {
  font-size: 1.0625rem;
}
:deep(.document-prose ul),
:deep(.document-prose ol) {
  padding-inline-start: 1.5rem;
}
:deep(.document-prose li > p) {
  margin-block: 0.25rem;
}
:deep(.document-prose blockquote) {
  margin: 1.25rem 0;
  padding: 0.25rem 1rem;
  border-inline-start: 3px solid theme.token('app-primary');
  background: theme.token('app-surface-soft');
}
:deep(.document-prose code) {
  padding: 0.125rem 0.3rem;
  border-radius: 0.25rem;
  background: theme.token('app-surface-soft');
  color: theme.token('app-link');
  font-family: ui-monospace, monospace;
  font-size: 0.875em;
}
:deep(.document-prose pre) {
  padding: 1rem 1.25rem;
  border: 1px solid theme.token('app-border');
  border-radius: 0.5rem;
  background: theme.token('app-surface-soft');
  overflow-x: auto;
}
:deep(.document-prose pre code) {
  padding: 0;
  background: transparent;
  color: theme.token('app-text');
}
:deep(.document-prose hr) {
  border: 0;
  border-top: 1px solid theme.token('app-border');
  margin-block: 2rem;
}
:deep(.document-prose a) {
  color: theme.token('app-link');
  text-decoration: underline;
}
:deep(.document-prose img) {
  max-width: 100%;
  height: auto;
  border-radius: 0.375rem;
}
:deep(.document-prose table) {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
}
:deep(.document-prose td),
:deep(.document-prose th) {
  padding: 0.5rem;
  border: 1px solid theme.token('app-border');
  vertical-align: top;
}
:deep(.document-prose th) {
  background: theme.token('app-surface-soft');
}
:deep(.document-prose ul[data-type='taskList']) {
  list-style: none;
  padding: 0;
}
:deep(.document-prose ul[data-type='taskList'] > li) {
  display: flex;
  gap: 0.5rem;
  align-items: baseline;
}
:deep(.document-prose ul[data-type='taskList'] > li > div) {
  flex: 1;
  min-width: 0;
}
:deep(.document-prose input[type='checkbox']) {
  accent-color: theme.token('app-primary');
}
:deep(.document-prose p.is-empty::before) {
  content: attr(data-placeholder);
  float: left;
  height: 0;
  color: theme.token('app-muted');
  pointer-events: none;
}
:deep(.ProseMirror-selectednode) {
  outline: 2px solid theme.token('app-link');
}
.block-menu {
  position: fixed;
  z-index: 7000;
  width: min(18rem, calc(100vw - 1.5rem));
  max-height: min(19rem, calc(100dvh - 1.5rem));
  overflow-y: auto;
  padding: 0.375rem;
  border: 1px solid theme.token('app-border');
  border-radius: 0.625rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');
  box-shadow: theme.token('app-card-shadow');
}
.block-menu-heading {
  padding: 0.375rem 0.5rem;
  font-size: 0.75rem;
  color: theme.token('app-muted');
}
.block-command,
.close-commands {
  display: flex;
  align-items: center;
  width: 100%;
  gap: 0.625rem;
  padding: 0.5rem;
  border: 0;
  border-radius: 0.3125rem;
  background: transparent;
  color: inherit;
  text-align: left;
  font: inherit;
  font-size: 0.8125rem;
  cursor: pointer;
}
.block-command:hover,
.block-command.is-selected {
  background: theme.token('app-notice');
}
.command-hint {
  margin-left: auto;
  color: theme.token('app-muted');
  font-size: 0.75rem;
}
.close-commands {
  border-top: 1px solid theme.token('app-border');
  border-radius: 0;
  margin-top: 0.375rem;
  color: theme.token('app-muted');
}
.close-commands kbd {
  margin-left: auto;
  font: inherit;
  font-size: 0.75rem;
}
.commands-empty {
  padding: 0.5rem;
  font-size: 0.8125rem;
  color: theme.token('app-muted');
}
@media (max-width: 599px) {
  :deep(.document-prose) {
    min-height: 18rem;
  }
  .editor-tools {
    margin-bottom: 1rem;
  }
}
</style>
