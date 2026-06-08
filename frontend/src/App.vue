<template>
  <v-app>
    <v-app-bar v-if="authStore.isLoggedIn" color="primary" elevation="2">
      <v-app-bar-nav-icon @click="drawer = !drawer" />
      <v-app-bar-title>
        <v-icon class="mr-2">mdi-queue-first-in-last-out</v-icon>
        Queue Management
      </v-app-bar-title>
      <v-spacer />
      <v-chip color="white" variant="tonal" class="mr-3" prepend-icon="mdi-account-circle">
        {{ authStore.username }}
      </v-chip>
      <v-btn icon @click="authStore.logout">
        <v-icon>mdi-logout</v-icon>
        <v-tooltip activator="parent">Logout</v-tooltip>
      </v-btn>
    </v-app-bar>

    <v-navigation-drawer v-if="authStore.isLoggedIn" v-model="drawer" temporary>
      <v-list-item prepend-icon="mdi-queue-first-in-last-out"
        title="Queue Management" :subtitle="authStore.username"
        class="bg-primary text-white py-4" />
      <v-divider />
      <v-list density="compact" nav>
        <v-list-item v-if="authStore.isOperator"
          prepend-icon="mdi-format-list-bulleted" title="Queues" to="/queue" />
        <v-list-item v-if="authStore.isOperator"
          prepend-icon="mdi-clipboard-pulse" title="Queue Board" to="/board" />
        <v-list-item prepend-icon="mdi-account-plus" title="Register Patient" to="/register" />
      </v-list>
      <template #append>
        <v-divider />
        <v-list density="compact" nav>
          <v-list-item prepend-icon="mdi-logout" title="Logout" @click="authStore.logout" />
        </v-list>
      </template>
    </v-navigation-drawer>

    <v-main>
      <router-view />
    </v-main>

    <!-- Global success snackbar -->
    <v-snackbar v-model="showSuccess" color="success" location="bottom right" :timeout="3000">
      <v-icon start>mdi-check-circle</v-icon>
      {{ queueStore.success }}
    </v-snackbar>

    <!-- Global error snackbar -->
    <v-snackbar v-model="showError" color="error" location="bottom right" :timeout="5000">
      <v-icon start>mdi-alert-circle</v-icon>
      {{ queueStore.error }}
      <template #actions>
        <v-btn variant="text" @click="queueStore.clearError()">Dismiss</v-btn>
      </template>
    </v-snackbar>
  </v-app>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAuthStore } from '@/stores/auth'
import { useQueueStore } from '@/stores/queue'

const authStore  = useAuthStore()
const queueStore = useQueueStore()
const drawer     = ref(false)

const showSuccess = computed({
  get: () => !!queueStore.success,
  set: () => {}
})
const showError = computed({
  get: () => !!queueStore.error,
  set: () => queueStore.clearError()
})
</script>
