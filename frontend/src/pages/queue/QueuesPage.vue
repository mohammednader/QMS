<template>
  <v-container>
    <v-row class="mb-4" align="center">
      <v-col>
        <div class="text-h5 font-weight-bold text-primary">
          <v-icon class="mr-2">mdi-format-list-bulleted</v-icon> Queues
        </div>
        <div class="text-body-2 text-grey">Manage all queues and their settings.</div>
      </v-col>
      <v-col cols="auto">
        <v-btn color="primary" prepend-icon="mdi-plus" @click="openDialog()">New Queue</v-btn>
      </v-col>
    </v-row>

    <v-progress-linear v-if="store.loading" indeterminate color="primary" class="mb-4" rounded />

    <v-row v-if="!store.loading && !store.queues.length">
      <v-col class="text-center py-12">
        <v-icon size="72" color="grey-lighten-2">mdi-playlist-plus</v-icon>
        <div class="text-h6 text-grey mt-3">No queues yet</div>
        <v-btn color="primary" class="mt-4" prepend-icon="mdi-plus" @click="openDialog()">
          Create First Queue
        </v-btn>
      </v-col>
    </v-row>

    <v-row>
      <v-col v-for="q in store.queues" :key="q.id" cols="12" sm="6" md="4">
        <v-card elevation="2" rounded="lg" class="h-100 d-flex flex-column"
          :opacity="q.isActive ? 1 : 0.6">
          <v-card-title class="pa-4 pb-2 d-flex align-start">
            <div class="flex-grow-1">
              <div class="text-subtitle-1 font-weight-bold text-truncate">
                {{ q.nameAr || q.name }}
              </div>
              <div class="text-caption text-grey">{{ q.name }}</div>
            </div>
            <v-chip :color="q.isActive ? 'success' : 'error'" size="x-small" class="ml-2 mt-1">
              {{ q.isActive ? 'Active' : 'Inactive' }}
            </v-chip>
          </v-card-title>

          <v-card-text class="flex-grow-1 pt-1 pb-2">
            <div v-if="q.description" class="text-body-2 text-grey-darken-1">
              {{ q.description }}
            </div>
          </v-card-text>

          <v-divider />
          <v-card-actions class="pa-2">
            <v-btn size="small" variant="tonal" color="primary" :to="`/queue/${q.id}`">
              <v-icon start>mdi-cog</v-icon> Settings
            </v-btn>
            <v-btn size="small" variant="tonal" color="secondary" :to="`/queue/${q.id}/board`">
              <v-icon start>mdi-clipboard-pulse</v-icon> Board
            </v-btn>
            <v-spacer />
            <v-btn icon size="small" variant="text" @click="openDialog(q)">
              <v-icon>mdi-pencil</v-icon>
            </v-btn>
            <v-btn icon size="small" variant="text" :color="q.isActive ? 'warning' : 'success'"
              @click="toggleActive(q)">
              <v-icon>{{ q.isActive ? 'mdi-pause-circle' : 'mdi-play-circle' }}</v-icon>
              <v-tooltip activator="parent">{{ q.isActive ? 'Deactivate' : 'Activate' }}</v-tooltip>
            </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>

    <!-- Add/Edit Queue Dialog -->
    <v-dialog v-model="dialog" max-width="520" persistent>
      <v-card rounded="lg">
        <v-card-title class="bg-primary text-white pa-4">
          <v-icon class="mr-2">{{ form.id ? 'mdi-pencil' : 'mdi-plus' }}</v-icon>
          {{ form.id ? 'Edit Queue' : 'New Queue' }}
        </v-card-title>
        <v-card-text class="pa-6">
          <v-row dense>
            <v-col cols="12">
              <v-text-field v-model="form.name" label="Queue Name (English)"
                variant="outlined" :rules="[v => !!v || 'Required']" />
            </v-col>
            <v-col cols="12">
              <v-text-field v-model="form.nameAr" label="اسم القائمة (عربي)"
                variant="outlined" dir="rtl" />
            </v-col>
            <v-col cols="12">
              <v-text-field v-model="form.description" label="Description"
                variant="outlined" />
            </v-col>
            <v-col cols="12">
              <v-switch v-model="form.isActive" label="Active" color="primary" hide-details />
            </v-col>
          </v-row>
        </v-card-text>
        <v-card-actions class="pa-4 pt-0">
          <v-spacer />
          <v-btn variant="text" @click="dialog = false">Cancel</v-btn>
          <v-btn color="primary" :loading="saving" @click="save">
            <v-icon start>mdi-content-save</v-icon> Save
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useQueueStore } from '@/stores/queue'

const store  = useQueueStore()
const dialog = ref(false)
const saving = ref(false)
const form   = ref({ id: 0, name: '', nameAr: '', description: '', isActive: true, orgId: 1 })

onMounted(() => store.getAllQueues())

function openDialog(q?: any) {
  form.value = q
    ? { id: q.id, name: q.name ?? '', nameAr: q.nameAr ?? '', description: q.description ?? '', isActive: q.isActive, orgId: q.orgId ?? 1 }
    : { id: 0, name: '', nameAr: '', description: '', isActive: true, orgId: 1 }
  dialog.value = true
}

async function save() {
  if (!form.value.name) return
  saving.value = true
  try {
    const r = await store.addUpdateQueue(form.value)
    if (r?.isValid !== false) { dialog.value = false; await store.getAllQueues() }
  } finally { saving.value = false }
}

async function toggleActive(q: any) {
  await store.toggleQueueActive(q.id)
  await store.getAllQueues()
}
</script>
