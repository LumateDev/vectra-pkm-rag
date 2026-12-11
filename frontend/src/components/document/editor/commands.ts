import type { ChainedCommands } from '@tiptap/core';

export interface BlockCommand {
  id: string;
  label: string;
  hint: string;
  icon: string;
  apply: (chain: ChainedCommands) => ChainedCommands;
}

// Новые команды добавляются здесь, независимо от отображения меню и сохранения документа.
export const blockCommands: BlockCommand[] = [
  {
    id: 'text',
    label: 'Текст',
    hint: 'Обычный абзац',
    icon: 'notes',
    apply: (chain) => chain.setParagraph(),
  },
  {
    id: 'h1',
    label: 'Заголовок 1',
    hint: '#',
    icon: 'title',
    apply: (chain) => chain.setHeading({ level: 1 }),
  },
  {
    id: 'h2',
    label: 'Заголовок 2',
    hint: '##',
    icon: 'title',
    apply: (chain) => chain.setHeading({ level: 2 }),
  },
  {
    id: 'h3',
    label: 'Заголовок 3',
    hint: '###',
    icon: 'title',
    apply: (chain) => chain.setHeading({ level: 3 }),
  },
  {
    id: 'bullet',
    label: 'Маркированный список',
    hint: '-',
    icon: 'format_list_bulleted',
    apply: (chain) => chain.toggleBulletList(),
  },
  {
    id: 'ordered',
    label: 'Нумерованный список',
    hint: '1.',
    icon: 'format_list_numbered',
    apply: (chain) => chain.toggleOrderedList(),
  },
  {
    id: 'quote',
    label: 'Цитата',
    hint: '>',
    icon: 'format_quote',
    apply: (chain) => chain.setBlockquote(),
  },
  {
    id: 'code',
    label: 'Блок кода',
    hint: '```',
    icon: 'code',
    apply: (chain) => chain.setCodeBlock(),
  },
];
