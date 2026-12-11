<template>
  <h1 id="document-title">
    <textarea
      v-if="editable"
      ref="textarea"
      v-model="title"
      rows="1"
      class="title-input"
      aria-label="Заголовок документа"
      placeholder="Без названия"
      :readonly="busy"
      @keydown="onKeydown"
    />
    <span v-else>{{ title }}</span>
  </h1>
</template>

<script setup lang="ts">
import { useTextareaAutosize } from '@vueuse/core';
const title = defineModel<string>({ required: true });
defineProps<{ editable: boolean; busy: boolean }>();
const emit = defineEmits<{ focusContent: [] }>();
const { textarea } = useTextareaAutosize({ input: title });
function onKeydown(event: KeyboardEvent) {
  if (event.key === 'Enter' && !event.isComposing) {
    event.preventDefault();
    emit('focusContent');
  }
}
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;
h1 {
  margin: 0;
  font-size: clamp(2rem, 4vw, 2.75rem);
  line-height: 1.2;
  font-weight: 700;
  letter-spacing: -0.025em;
  overflow-wrap: anywhere;
}
.title-input {
  display: block;
  width: 100%;
  padding: 0;
  margin: 0;
  border: 0;
  resize: none;
  overflow: hidden;
  background: transparent;
  color: inherit;
  font: inherit;
  letter-spacing: inherit;
  outline: none;
}
.title-input::placeholder {
  color: theme.token('app-muted');
}
</style>
