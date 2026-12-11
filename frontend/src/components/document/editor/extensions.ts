import StarterKit from '@tiptap/starter-kit';
import { Markdown } from '@tiptap/markdown';
import Placeholder from '@tiptap/extension-placeholder';
import { TableKit } from '@tiptap/extension-table';
import Image from '@tiptap/extension-image';
import TaskList from '@tiptap/extension-task-list';
import TaskItem from '@tiptap/extension-task-item';

// Расширения редактора не зависят от API. При добавлении Collaboration
// локальная UndoRedo заменяется историей совместного документа.
export function createDocumentExtensions() {
  return [
    StarterKit.configure({
      link: { openOnClick: false, protocols: ['http', 'https', 'mailto'] },
      underline: false,
    }),
    Markdown,
    Placeholder.configure({
      placeholder: 'Начните писать или введите / для выбора блока',
      showOnlyCurrent: true,
    }),
    TableKit.configure({ table: { resizable: false } }),
    Image.configure({ allowBase64: false }),
    TaskList,
    TaskItem.configure({
      nested: true,
      a11y: { checkboxLabel: (node) => `Задача: ${node.textContent || 'Без названия'}` },
    }),
  ];
}
