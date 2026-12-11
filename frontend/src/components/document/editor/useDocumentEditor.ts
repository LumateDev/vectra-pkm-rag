import { computed, ref, watch, type Ref } from 'vue';
import { useEditor } from '@tiptap/vue-3';
import type { Editor } from '@tiptap/core';
import type { Node as ProseMirrorNode } from '@tiptap/pm/model';
import { createDocumentExtensions } from './extensions';
import { blockCommands, type BlockCommand } from './commands';
import type { DocumentHeading } from './types';

export function useDocumentEditor(
  markdown: Ref<string>,
  editable: Ref<boolean>,
  onHeadings: (headings: DocumentHeading[]) => void,
) {
  const slash = ref<{ from: number; to: number; query: string; top: number; left: number }>();
  const selectedCommand = ref(0);
  const canUndo = ref(false);
  const canRedo = ref(false);
  let dismissedFrom: number | undefined;
  let emittedMarkdown = markdown.value;
  let sourceMarkdown = markdown.value;
  let sourceDocument: ProseMirrorNode | undefined;
  const commands = computed(() =>
    blockCommands.filter((command) =>
      `${command.label} ${command.id}`
        .toLowerCase()
        .includes(slash.value?.query.toLowerCase() ?? ''),
    ),
  );

  function updateOutline(instance: Editor) {
    const headings: DocumentHeading[] = [];
    instance.state.doc.descendants((node) => {
      if (node.type.name === 'heading')
        headings.push({
          index: headings.length,
          level: Number(node.attrs.level),
          title: node.textContent || 'Без названия',
        });
    });
    onHeadings(headings);
  }

  function updateSelection(instance: Editor) {
    canUndo.value = instance.can().undo();
    canRedo.value = instance.can().redo();
    const { $from, empty, from } = instance.state.selection;
    const match =
      instance.isEditable && empty && $from.parent.type.name === 'paragraph'
        ? /^\/([^\s/]*)$/.exec($from.parent.textBetween(0, $from.parentOffset))
        : null;
    if (!match) {
      slash.value = undefined;
      dismissedFrom = undefined;
      return;
    }
    if (dismissedFrom === $from.start()) return;
    const query = match[1] ?? '';
    if (slash.value?.query !== query) selectedCommand.value = 0;
    const rect = instance.view.coordsAtPos(from);
    slash.value = { from: $from.start(), to: from, query, top: rect.bottom + 8, left: rect.left };
  }

  function closeCommands() {
    dismissedFrom = slash.value?.from;
    slash.value = undefined;
  }

  function applyCommand(command: BlockCommand) {
    const instance = editor.value;
    const range = slash.value;
    if (!instance || !range || !instance.isEditable) return;
    slash.value = undefined;
    command.apply(instance.chain().focus().deleteRange({ from: range.from, to: range.to })).run();
  }

  const editor = useEditor({
    extensions: createDocumentExtensions(),
    content: markdown.value,
    contentType: 'markdown',
    editable: editable.value,
    editorProps: {
      attributes: () => ({
        class: 'document-prose',
        role: editable.value ? 'textbox' : 'document',
        'aria-label': 'Содержимое документа',
        'aria-multiline': 'true',
        'aria-readonly': String(!editable.value),
        spellcheck: 'true',
      }),
      handleKeyDown: (_view, event) => {
        if (event.isComposing) return false;
        if (!slash.value) return false;
        if (event.key === 'Escape') {
          closeCommands();
          return true;
        }
        if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
          const direction = event.key === 'ArrowDown' ? 1 : -1;
          selectedCommand.value =
            (selectedCommand.value + direction + commands.value.length) %
            (commands.value.length || 1);
          return true;
        }
        if (event.key === 'Enter' && commands.value[selectedCommand.value]) {
          applyCommand(commands.value[selectedCommand.value]!);
          return true;
        }
        return false;
      },
      handlePaste: (_view, event) => {
        // Markdown из буфера проходит через ту же схему, что и сохранённый документ.
        const text = event.clipboardData?.getData('text/plain');
        if (!text || event.clipboardData?.getData('text/html')) return false;
        editor.value?.commands.insertContent(text, { contentType: 'markdown' });
        return true;
      },
    },
    onCreate: ({ editor: instance }) => {
      sourceDocument = instance.state.doc;
      updateOutline(instance);
    },
    onUpdate: ({ editor: instance }) => {
      // Отмена всех изменений возвращает исходный Markdown без нормализации пробелов.
      emittedMarkdown = sourceDocument?.eq(instance.state.doc)
        ? sourceMarkdown
        : instance.getMarkdown();
      markdown.value = emittedMarkdown;
      updateOutline(instance);
      updateSelection(instance);
    },
    onSelectionUpdate: ({ editor: instance }) => updateSelection(instance),
    onTransaction: ({ editor: instance }) => {
      canUndo.value = instance.can().undo();
      canRedo.value = instance.can().redo();
    },
  });

  watch(editable, (value) => {
    editor.value?.setEditable(value);
    if (!value) closeCommands();
  });
  watch(markdown, (value) => {
    if (value === emittedMarkdown || !editor.value) return;
    emittedMarkdown = value;
    editor.value.commands.setContent(value, { contentType: 'markdown', emitUpdate: false });
    sourceMarkdown = value;
    sourceDocument = editor.value.state.doc;
    updateOutline(editor.value);
  });

  function scrollToHeading(index: number) {
    editor.value?.view.dom
      .querySelectorAll('h1,h2,h3,h4,h5,h6')
      [index]?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  }

  return {
    editor,
    slash,
    commands,
    selectedCommand,
    canUndo,
    canRedo,
    closeCommands,
    applyCommand,
    scrollToHeading,
    updateMenuPosition: () => {
      if (slash.value && editor.value) updateSelection(editor.value);
    },
  };
}
