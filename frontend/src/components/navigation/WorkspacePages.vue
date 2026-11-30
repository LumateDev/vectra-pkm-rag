<template>
  <nav class="workspace-pages" aria-label="Страницы рабочего пространства">
    <section aria-labelledby="shared-pages-heading">
      <h2 id="shared-pages-heading">Общие</h2>
      <p class="message">Нет общих страниц.</p>
      <q-btn
        class="add-page"
        flat
        dense
        no-caps
        icon="add"
        label="Добавить"
        aria-label="Добавить общую страницу"
        disable
        title="Общие страницы будут доступны позже"
      />
    </section>

    <section aria-labelledby="private-pages-heading">
      <h2 id="private-pages-heading">Личные</h2>
      <p v-if="projects.status === 'loading'" class="message" role="status">Загружаем страницы…</p>
      <div v-if="projects.status === 'error'">
        <p class="message error" role="alert">{{ projects.error }}</p>
        <q-btn label="Повторить" flat no-caps size="0.8125rem" @click="loadProjects" />
      </div>

      <ul v-if="visibleProjects.length" class="page-list">
        <li v-for="project in visibleProjects" :key="project.id">
          <div class="page-row">
            <q-btn
              class="tree-toggle"
              flat
              dense
              :disable="Boolean(query)"
              :icon="isExpanded(project.id) ? 'expand_more' : 'chevron_right'"
              size="0.875rem"
              :aria-expanded="isExpanded(project.id)"
              :aria-controls="`page-notes-${project.id}`"
              :aria-label="`${isExpanded(project.id) ? 'Свернуть' : 'Развернуть'} страницу «${project.name}»`"
              @click="toggleProject(project.id)"
            />
            <router-link
              class="page-link"
              :to="{ name: 'project', params: { id: project.id } }"
              :title="project.name"
              :class="{ 'active-branch': project.id === activeProjectId }"
            >
              <q-icon name="article" size="1rem" aria-hidden="true" />
              <span>{{ project.name }}</span>
            </router-link>
          </div>

          <div v-show="isExpanded(project.id)" :id="`page-notes-${project.id}`" class="note-branch">
            <p
              v-if="notesByProject.get(project.id)?.status === 'loading'"
              class="message"
              role="status"
            >
              Загружаем заметки…
            </p>
            <div v-else-if="notesByProject.get(project.id)?.status === 'error'">
              <p class="message error" role="alert">{{ notesByProject.get(project.id)?.error }}</p>
              <q-btn
                label="Повторить"
                flat
                no-caps
                size="0.8125rem"
                @click="loadNotes(project.id)"
              />
            </div>
            <ul v-else-if="visibleNotes(project).length" class="page-list">
              <li v-for="note in visibleNotes(project)" :key="note.id">
                <router-link
                  class="page-link"
                  :to="{ name: 'note', params: { id: project.id, noteId: note.id } }"
                  :title="note.title"
                >
                  <q-icon name="description" size="1rem" aria-hidden="true" />
                  <span>{{ note.title }}</span>
                </router-link>
              </li>
            </ul>
            <p v-else-if="!query" class="message">Пока нет заметок.</p>
          </div>
        </li>
      </ul>
      <p v-else-if="projects.status === 'ready'" class="message" role="status">
        {{ isSearching ? 'Ищем заметки…' : query ? 'Ничего не найдено.' : 'Пока нет страниц.' }}
      </p>
      <p v-if="hasSearchErrors" class="message error" role="status">
        Часть заметок недоступна для поиска.
      </p>
      <q-btn
        class="add-page"
        flat
        dense
        no-caps
        icon="add"
        label="Добавить"
        aria-label="Добавить личную страницу"
        @click="emit('create-page')"
      />
    </section>
  </nav>
</template>

<script setup lang="ts">
import { computed, reactive, watch } from 'vue';
import { useRoute } from 'vue-router';
import type { ProjectResponse } from '../../api/generated/models';
import { useWorkspace } from '../../composables/useWorkspace';

const props = defineProps<{ search: string }>();
const emit = defineEmits<{ 'create-page': [] }>();
const route = useRoute();
const { activeProjects, projects, notesByProject, loadProjects, loadNotes } = useWorkspace();
const expanded = reactive(new Set<string>());
const activeProjectId = computed(() =>
  typeof route.params.id === 'string' ? route.params.id : undefined,
);
const query = computed(() => props.search.trim().toLocaleLowerCase('ru'));
const searchActive = computed(() => Boolean(query.value));
const isSearching = computed(
  () =>
    searchActive.value &&
    activeProjects.value.some(({ id }) => notesByProject.get(id)?.status === 'loading'),
);
const hasSearchErrors = computed(
  () =>
    searchActive.value &&
    activeProjects.value.some(({ id }) => notesByProject.get(id)?.status === 'error'),
);
const visibleProjects = computed(() =>
  activeProjects.value.filter((project) => matches(project.name) || visibleNotes(project).length),
);

function matches(title: string) {
  return title.toLocaleLowerCase('ru').includes(query.value);
}

function visibleNotes(project: ProjectResponse) {
  const notes = notesByProject.get(project.id)?.items ?? [];
  return matches(project.name) ? notes : notes.filter((note) => matches(note.title));
}

function isExpanded(id: string) {
  return searchActive.value || expanded.has(id);
}

watch([searchActive, activeProjects], ([searching, items]) => {
  if (searching) {
    for (const { id } of items) {
      if (!notesByProject.has(id)) void loadNotes(id);
    }
  }
});

watch(
  activeProjectId,
  (id) => {
    if (!id) return;
    expanded.add(id);
    if (!notesByProject.has(id)) void loadNotes(id);
  },
  { immediate: true },
);

function toggleProject(id: string) {
  if (expanded.delete(id)) return;
  expanded.add(id);
  void loadNotes(id);
}
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;

.workspace-pages {
  flex: 1;
  min-height: 0;
  padding: 0.375rem 0.75rem 0.75rem;
  overflow: auto;
  overscroll-behavior: contain;
  scrollbar-width: thin;

  section + section {
    margin-block-start: 1rem;
  }

  h2 {
    margin: 0 0 0.375rem;
    padding-inline: 0.375rem;
    color: theme.token('app-muted');
    font-size: 0.75rem;
    font-weight: 650;
    line-height: 1.4;
  }
}

.message {
  margin: 0;
  padding: 0.375rem;
  color: theme.token('app-muted');
  font-size: 0.8125rem;
  overflow-wrap: anywhere;
}

.add-page {
  width: 100%;
  margin-top: 0.25rem;
  padding: 0.25rem 0.375rem;
  color: theme.token('app-muted');
  font-size: 0.8125rem;

  :deep(.q-btn__content) {
    justify-content: flex-start;
    gap: 0.375rem;
  }
}

.error {
  color: theme.token('app-negative');
}

.page-list {
  display: grid;
  gap: 0.125rem;
  margin: 0;
  padding: 0;
  list-style: none;
}

.page-row {
  display: flex;
  align-items: stretch;
}

.tree-toggle {
  flex: 0 0 1.75rem;
  border-radius: 0.375rem;
  color: theme.token('app-muted');
}

.page-link {
  display: flex;
  flex: 1;
  min-width: 0;
  min-height: 2.125rem;
  align-items: center;
  gap: 0.45rem;
  padding: 0.25rem 0.375rem;
  border-radius: 0.375rem;
  color: inherit;
  font-size: 0.875rem;
  text-decoration: none;

  span {
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }

  &:hover {
    background: theme.token('app-surface-soft');
  }

  &:focus-visible {
    outline-offset: -2px;
  }

  &[aria-current='page'],
  &.active-branch {
    background: theme.token('app-notice');
    color: theme.token('app-link');
  }
}

.note-branch {
  margin: 0.125rem 0 0.25rem 1rem;
  padding-inline-start: 0.5rem;
  border-inline-start: 1px solid theme.token('app-border');
}

@media (pointer: coarse) {
  .page-link {
    min-height: 2.75rem;
  }

  .tree-toggle {
    flex-basis: 2.75rem;
  }
}
</style>
