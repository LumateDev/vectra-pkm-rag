<template>
  <div class="account">
    <q-btn
      class="account-trigger"
      flat
      no-caps
      :aria-expanded="menuOpen"
      :aria-label="`Рабочие пространства. Выбрано: ${name}`"
      aria-haspopup="menu"
      :loading="auth.isLoggingOut"
    >
      <span class="avatar" aria-hidden="true">{{ initials }}</span>
      <span class="account-name">{{ name }}</span>
      <q-icon name="unfold_more" size="1rem" aria-hidden="true" />

      <q-menu
        v-model="menuOpen"
        class="workspace-account-menu"
        anchor="top left"
        self="bottom left"
        :offset="[0, 6]"
      >
        <div class="space-summary">
          <span class="avatar space-avatar" aria-hidden="true">{{ initials }}</span>
          <div class="space-description">
            <strong>{{ name }}</strong>
            <span>{{ roleLabel }}</span>
          </div>
        </div>
        <q-separator class="account-divider" />
        <q-list>
          <q-item v-close-popup clickable @click="settingsOpen = true">
            <q-item-section avatar>
              <q-icon name="settings" size="1.125rem" aria-hidden="true" />
            </q-item-section>
            <q-item-section>Настройки приложения</q-item-section>
          </q-item>
          <q-item v-close-popup clickable @click="managementOpen = true">
            <q-item-section avatar>
              <q-icon name="workspaces" size="1.125rem" aria-hidden="true" />
            </q-item-section>
            <q-item-section>Управление пространством</q-item-section>
          </q-item>
          <q-item v-if="isOwner" clickable disable>
            <q-item-section avatar>
              <q-icon name="person_add_alt" size="1.125rem" aria-hidden="true" />
            </q-item-section>
            <q-item-section>Пригласить участников</q-item-section>
          </q-item>
          <q-separator class="account-divider" />
          <q-item-label class="account-email" header>{{ auth.currentUser?.email }}</q-item-label>
          <q-item
            v-for="space in spaces"
            :key="space.id"
            v-close-popup
            :active="space.id === activeSpace?.id"
            :aria-current="space.id === activeSpace?.id ? 'true' : undefined"
            clickable
            @click="openSpace(space.id)"
          >
            <q-item-section avatar>
              <span class="space-symbol" aria-hidden="true">{{
                space.name.slice(0, 1).toLocaleUpperCase('ru')
              }}</span>
            </q-item-section>
            <q-item-section>{{ space.name }}</q-item-section>
            <q-item-section v-if="space.role === 'guest'" side>
              <span class="guest-badge">Гость</span>
            </q-item-section>
            <q-item-section v-if="space.id === activeSpace?.id" side>
              <q-icon name="check" size="1rem" aria-label="Выбрано" />
            </q-item-section>
          </q-item>
          <q-item v-close-popup clickable @click="createOpen = true">
            <q-item-section avatar>
              <q-icon name="add" size="1.125rem" aria-hidden="true" />
            </q-item-section>
            <q-item-section>Новое пространство</q-item-section>
          </q-item>
          <q-separator class="account-divider" />
          <q-item v-close-popup clickable @click="logout">
            <q-item-section avatar>
              <q-icon name="logout" size="1.125rem" aria-hidden="true" />
            </q-item-section>
            <q-item-section>Выйти</q-item-section>
          </q-item>
        </q-list>
      </q-menu>
    </q-btn>

    <q-dialog
      v-model="managementOpen"
      :persistent="isRenaming"
      aria-labelledby="manage-space-heading"
      @before-show="startRename"
    >
      <q-card class="account-dialog">
        <q-card-section class="dialog-heading">
          <h2 id="manage-space-heading">Управление пространством</h2>
          <q-btn
            v-close-popup
            flat
            round
            icon="close"
            size="0.875rem"
            aria-label="Закрыть управление пространством"
            :disable="isRenaming"
          />
        </q-card-section>
        <q-card-section class="appearance-settings">
          <q-form class="appearance-settings" @submit="renameWorkspace">
            <q-input
              v-model="renameName"
              outlined
              label="Название пространства"
              :readonly="!isOwner || isRenaming"
              @update:model-value="renameError = ''"
            />
            <p v-if="renameError" class="rename-error" role="alert">{{ renameError }}</p>
            <q-btn
              v-if="isOwner"
              type="submit"
              no-caps
              color="primary"
              label="Сохранить название"
              :loading="isRenaming"
              :disable="!renameName.trim() || renameName.trim() === name"
            />
          </q-form>
          <dl class="profile-fields">
            <div>
              <dt>Ваша роль</dt>
              <dd>{{ roleLabel }}</dd>
            </div>
          </dl>
          <q-btn
            v-if="isOwner"
            outline
            no-caps
            icon="person_add_alt"
            label="Пригласить участников"
            disable
          />
        </q-card-section>
      </q-card>
    </q-dialog>

    <q-dialog v-model="createOpen" aria-labelledby="create-space-heading" @hide="spaceName = ''">
      <q-card class="account-dialog">
        <q-card-section class="dialog-heading">
          <h2 id="create-space-heading">Новое пространство</h2>
          <q-btn v-close-popup flat round icon="close" size="0.875rem" aria-label="Закрыть" />
        </q-card-section>
        <q-card-section>
          <q-form class="appearance-settings" @submit="createWorkspace">
            <q-input
              v-model="spaceName"
              autofocus
              outlined
              label="Название пространства"
              maxlength="100"
            />
            <q-btn
              type="submit"
              no-caps
              label="Создать"
              color="primary"
              :disable="!spaceName.trim()"
            />
          </q-form>
        </q-card-section>
      </q-card>
    </q-dialog>

    <q-dialog
      v-model="settingsOpen"
      aria-labelledby="settings-heading"
      @before-show="app.loadApiVersion"
    >
      <q-card class="account-dialog">
        <q-card-section class="dialog-heading">
          <h2 id="settings-heading">Настройки</h2>
          <q-btn
            v-close-popup
            flat
            round
            icon="close"
            size="0.875rem"
            aria-label="Закрыть настройки"
          />
        </q-card-section>
        <q-card-section class="appearance-settings">
          <q-select
            :model-value="app.themeMode"
            :options="themeModes"
            label="Тема оформления"
            outlined
            emit-value
            map-options
            @update:model-value="app.setTheme"
          />
          <q-select
            :model-value="app.themeScheme"
            :options="themeSchemes"
            label="Палитра"
            outlined
            emit-value
            map-options
            @update:model-value="app.setThemeScheme"
          />
          <q-select
            :model-value="app.appFontSize"
            :options="fontSizes"
            label="Размер текста"
            outlined
            emit-value
            map-options
            @update:model-value="app.setAppFontSize"
          />
        </q-card-section>
        <q-card-section>
          <dl class="versions" aria-label="Версии приложения">
            <div>
              <dt>Клиент</dt>
              <dd>{{ app.clientVersion }}</dd>
            </div>
            <div>
              <dt>API</dt>
              <dd>{{ app.apiVersion ?? '—' }}</dd>
            </div>
          </dl>
        </q-card-section>
      </q-card>
    </q-dialog>
  </div>
</template>

<script setup lang="ts">
import { computed, ref } from 'vue';
import { useRouter } from 'vue-router';
import { getApiErrorMessage } from '../../api/axios-instance';
import { useNotify } from '../../composables/useNotify';
import { useWorkspace } from '../../composables/useWorkspace';
import { useAppStore } from '../../stores/app';
import { useAuthStore } from '../../stores/auth';

const auth = useAuthStore();
const app = useAppStore();
const { notifyError } = useNotify();
const { spaces, activeSpace, selectSpace, createSpace, renameSpace } = useWorkspace();
const router = useRouter();
const menuOpen = ref(false);
const managementOpen = ref(false);
const renameName = ref('');
const renameError = ref('');
const isRenaming = ref(false);
const isOwner = computed(() => activeSpace.value?.role === 'owner');
const roleLabel = computed(
  () =>
    ({ owner: 'Владелец', member: 'Участник', guest: 'Гость' })[activeSpace.value?.role ?? ''] ??
    '',
);
const createOpen = ref(false);
const spaceName = ref('');
const settingsOpen = ref(false);
const themeModes = [
  { label: 'Как в системе', value: 'system' },
  { label: 'Светлая', value: 'light' },
  { label: 'Тёмная', value: 'dark' },
];
const themeSchemes = [
  { label: 'Индиго', value: 'neutral-indigo' },
  { label: 'Графит и мята', value: 'graphite-mint' },
  { label: 'Сталь и янтарь', value: 'steel-amber' },
  { label: 'Тихий океан', value: 'pacific-ocean' },
];
const fontSizes = [
  { label: 'Мелкий', value: 'small' },
  { label: 'Стандартный', value: 'medium' },
  { label: 'Крупный', value: 'large' },
];
const name = computed(() => activeSpace.value?.name ?? 'Выберите пространство');
const initials = computed(() =>
  name.value
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((part) => Array.from(part)[0] ?? '')
    .join('')
    .toLocaleUpperCase('ru'),
);

async function logout() {
  try {
    await auth.logout();
  } catch (error) {
    notifyError(getApiErrorMessage(error));
  }
}

async function openSpace(id: string) {
  selectSpace(id);
  await router.push({ name: 'workspace' });
}

async function createWorkspace() {
  const name = spaceName.value.trim();
  if (!name) return;
  createOpen.value = false;
  try {
    await openSpace(await createSpace(name));
  } catch (error) {
    notifyError(getApiErrorMessage(error));
  }
}

function startRename() {
  renameName.value = name.value;
  renameError.value = '';
}

async function renameWorkspace() {
  const space = activeSpace.value;
  const newName = renameName.value.trim();
  if (!space || !isOwner.value || !newName || isRenaming.value) return;

  isRenaming.value = true;
  renameError.value = '';
  try {
    await renameSpace(space.id, newName);
    renameName.value = newName;
  } catch (error) {
    renameError.value = getApiErrorMessage(error);
  } finally {
    isRenaming.value = false;
  }
}
</script>

<style scoped lang="scss">
@use '../../css/theme/contract' as theme;

.account {
  min-width: 0;
}

.account-trigger {
  width: 100%;
  padding: 0.375rem 0.5rem;
  border-radius: 0.45rem;
  color: theme.token('app-text');
  font-size: 0.875rem;

  :deep(.q-btn__content) {
    justify-content: flex-start;
    flex-wrap: nowrap;
    gap: 0.625rem;
    min-width: 0;
  }

  :deep(.q-icon) {
    color: theme.token('app-muted');
  }
}

.avatar {
  display: grid;
  flex: 0 0 auto;
  place-items: center;
  min-width: 1.875rem;
  min-height: 1.875rem;
  padding: 0.125rem 0.25rem;
  border-radius: 0.5rem;
  background: theme.token('app-notice');
  color: theme.token('app-link');
  font-size: 0.75rem;
  font-weight: 650;
}

.account-name {
  flex: 1;
  min-width: 0;
  overflow: hidden;
  text-align: start;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.account-dialog {
  border: 1px solid theme.token('app-border');
  background: theme.token('app-surface');
  color: theme.token('app-text');
}

:global(.workspace-account-menu) {
  width: 18rem;
  max-width: calc(100vw - 1rem);
  padding: 0.25rem;
  border: 1px solid theme.token('app-border');
  border-radius: 0.625rem;
  background: theme.token('app-surface');
  color: theme.token('app-text');
  font-size: 0.8125rem;
}

:global(.workspace-account-menu .q-item) {
  align-items: center;
  min-height: 2rem;
  padding: 0.25rem 0.5rem;
  border-radius: 0.25rem;
}

:global(.workspace-account-menu .q-item__section--avatar) {
  min-width: 1.75rem;
  padding-right: 0.5rem;
}

:global(.workspace-account-menu .q-item__section--main) {
  overflow-wrap: anywhere;
}

:global(.workspace-account-menu .q-item__section--side) {
  color: inherit;
}

:global(.workspace-account-menu .q-item__label--header) {
  padding: 0.625rem 0.5rem 0.375rem;
  color: theme.token('app-muted');
  font-size: 0.6875rem;
}

@media (pointer: coarse) {
  :global(.workspace-account-menu .q-item) {
    min-height: 2.75rem;
  }
}

.space-summary {
  display: flex;
  align-items: center;
  gap: 0.625rem;
  padding: 0.375rem 0.5rem 0.625rem;
}

.space-avatar {
  min-width: 2rem;
  min-height: 2rem;
}

.space-description {
  display: grid;
  gap: 0.125rem;
  min-width: 0;
  font-size: 0.875rem;

  strong {
    overflow-wrap: anywhere;
  }
  > span {
    color: theme.token('app-muted');
    font-size: 0.75rem;
  }
}

.space-symbol {
  display: grid;
  place-items: center;
  width: 1.25rem;
  height: 1.25rem;
  border-radius: 0.25rem;
  background: theme.token('app-notice');
  color: theme.token('app-link');
  font-size: 0.75rem;
}

.account-email {
  overflow-wrap: anywhere;
}

.guest-badge {
  padding: 0.125rem 0.375rem;
  border-radius: 0.25rem;
  background: theme.token('app-notice');
  color: theme.token('app-link');
  font-size: 0.6875rem;
}

.account-divider {
  margin-block: 0.25rem;
  background: theme.token('app-border');
}

.account-dialog {
  width: 25rem;
  border-radius: 0.875rem;
}

.dialog-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.75rem;
}

.dialog-heading {
  border-bottom: 1px solid theme.token('app-border');

  h2 {
    margin: 0;
    font-size: 1.25rem;
    line-height: 1.25;
    font-weight: 650;
  }
}

.profile-fields {
  display: grid;
  gap: 1rem;
  margin: 0;

  dt {
    color: theme.token('app-muted');
  }

  dd {
    margin: 0.2rem 0 0;
    overflow-wrap: anywhere;
  }
}

.appearance-settings {
  display: grid;
  gap: 0.75rem;
}

.rename-error {
  margin: 0;
  color: theme.token('app-negative');
}

.versions {
  display: flex;
  flex-wrap: wrap;
  gap: 0.5rem 1.25rem;
  margin: 0;
  color: theme.token('app-muted');
  font-size: 0.8125rem;

  div {
    display: flex;
    gap: 0.375rem;
  }

  dd {
    margin: 0;
  }
}
</style>
