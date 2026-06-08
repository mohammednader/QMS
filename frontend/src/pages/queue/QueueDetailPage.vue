<template>
  <v-container>
    <v-btn variant="text" color="grey" size="small" to="/queue" class="mb-2">
      <v-icon start>mdi-arrow-left</v-icon> Back to Queues
    </v-btn>

    <div class="text-h5 font-weight-bold text-primary mb-1">
      {{ store.currentQueue?.queue?.nameAr || store.currentQueue?.queue?.name || 'Queue Settings' }}
    </div>
    <div class="text-body-2 text-grey mb-4">Configure windows, statuses and request types.</div>

    <v-tabs v-model="tab" color="primary" class="mb-1">
      <v-tab value="windows">
        <v-icon start>mdi-desktop-mac</v-icon> Windows
        <v-chip size="x-small" class="ml-2">{{ store.currentQueue?.windows?.length ?? 0 }}</v-chip>
      </v-tab>
      <v-tab value="statuses">
        <v-icon start>mdi-state-machine</v-icon> Statuses
        <v-chip size="x-small" class="ml-2">{{ store.currentQueue?.statuses?.length ?? 0 }}</v-chip>
      </v-tab>
      <v-tab value="requestTypes">
        <v-icon start>mdi-tag</v-icon> Request Types
        <v-chip size="x-small" class="ml-2">{{ store.currentQueue?.requestTypes?.length ?? 0 }}</v-chip>
      </v-tab>
    </v-tabs>

    <v-window v-model="tab">

      <!-- ── Windows ──────────────────────────────────────────────────── -->
      <v-window-item value="windows">
        <v-card class="mt-3" rounded="lg">
          <v-card-title class="d-flex align-center pa-4">
            Windows
            <v-spacer />
            <v-btn size="small" color="primary" prepend-icon="mdi-plus" @click="openWindowDialog()">
              Add Window
            </v-btn>
          </v-card-title>
          <v-list v-if="store.currentQueue?.windows?.length" lines="two">
            <v-list-item v-for="w in store.currentQueue.windows" :key="w.id" class="border-b">
              <template #prepend>
                <v-icon :color="w.assignedEmployee ? 'success' : 'grey'">mdi-desktop-mac</v-icon>
              </template>
              <template #title>{{ w.nameAr || w.name }}</template>
              <template #subtitle>
                <span v-if="w.assignedEmployee" class="text-success">
                  <v-icon size="12">mdi-account</v-icon> {{ w.assignedEmployee }}
                </span>
                <span v-else class="text-grey">Unassigned</span>
                <span v-if="w.clinicId" class="ml-2 text-grey">· Clinic: {{ w.clinicId }}</span>
              </template>
              <template #append>
                <v-btn icon size="x-small" variant="text" color="primary" class="mr-1"
                  @click="openWindowDialog(w)">
                  <v-icon>mdi-pencil</v-icon>
                </v-btn>
                <v-btn icon size="x-small" variant="text" color="error" @click="delWindow(w.id)">
                  <v-icon>mdi-delete</v-icon>
                </v-btn>
              </template>
            </v-list-item>
          </v-list>
          <v-card-text v-else class="text-center py-8 text-grey">
            <v-icon size="48" color="grey-lighten-2">mdi-desktop-mac-off</v-icon>
            <div class="mt-2">No windows configured yet.</div>
          </v-card-text>
        </v-card>
      </v-window-item>

      <!-- ── Statuses ─────────────────────────────────────────────────── -->
      <v-window-item value="statuses">
        <v-card class="mt-3" rounded="lg">
          <v-card-title class="d-flex align-center pa-4">
            Queue Statuses
            <v-chip size="x-small" color="primary" variant="tonal" class="ml-2">
              Sorted by order
            </v-chip>
            <v-spacer />
            <v-btn size="small" color="primary" prepend-icon="mdi-plus" @click="openStatusDialog()">
              Add Status
            </v-btn>
          </v-card-title>
          <v-list v-if="store.currentQueue?.statuses?.length"
            :items="[...store.currentQueue.statuses].sort((a,b)=>a.sorting-b.sorting)">
            <v-list-item v-for="s in [...(store.currentQueue?.statuses??[])].sort((a,b)=>a.sorting-b.sorting)"
              :key="s.id" class="border-b">
              <template #prepend>
                <v-avatar :color="statusColor(s.sorting)" size="28">
                  <span class="text-white text-caption">{{ s.sorting }}</span>
                </v-avatar>
              </template>
              <template #title>{{ s.nameAr || s.name }}</template>
              <template #subtitle>{{ s.name }}</template>
              <template #append>
                <v-btn icon size="x-small" variant="text" color="primary" class="mr-1"
                  @click="openStatusDialog(s)">
                  <v-icon>mdi-pencil</v-icon>
                </v-btn>
                <v-btn icon size="x-small" variant="text" color="error" @click="delStatus(s.id)">
                  <v-icon>mdi-delete</v-icon>
                </v-btn>
              </template>
            </v-list-item>
          </v-list>
          <v-card-text v-else class="text-center py-8 text-grey">
            <v-icon size="48" color="grey-lighten-2">mdi-state-machine</v-icon>
            <div class="mt-2">No statuses configured.</div>
          </v-card-text>
        </v-card>
      </v-window-item>

      <!-- ── Request Types ────────────────────────────────────────────── -->
      <v-window-item value="requestTypes">
        <v-card class="mt-3" rounded="lg">
          <v-card-title class="d-flex align-center pa-4">
            Request Types
            <v-spacer />
            <v-btn size="small" color="primary" prepend-icon="mdi-plus" @click="openRtDialog()">
              Add Type
            </v-btn>
          </v-card-title>
          <v-list v-if="store.currentQueue?.requestTypes?.length">
            <v-list-item v-for="r in store.currentQueue.requestTypes" :key="r.id" class="border-b">
              <template #prepend>
                <v-icon color="primary">mdi-tag</v-icon>
              </template>
              <template #title>{{ r.nameAr || r.name }}</template>
              <template #subtitle>{{ r.name }}</template>
              <template #append>
                <v-btn icon size="x-small" variant="text" color="primary" class="mr-1"
                  @click="openRtDialog(r)">
                  <v-icon>mdi-pencil</v-icon>
                </v-btn>
                <v-btn icon size="x-small" variant="text" color="error" @click="delRt(r.id)">
                  <v-icon>mdi-delete</v-icon>
                </v-btn>
              </template>
            </v-list-item>
          </v-list>
          <v-card-text v-else class="text-center py-8 text-grey">
            <v-icon size="48" color="grey-lighten-2">mdi-tag-off</v-icon>
            <div class="mt-2">No request types configured.</div>
          </v-card-text>
        </v-card>
      </v-window-item>
    </v-window>

    <!-- Window Dialog -->
    <v-dialog v-model="windowDialog" max-width="480" persistent>
      <v-card rounded="lg">
        <v-card-title class="bg-primary text-white pa-4">
          {{ windowForm.id ? 'Edit Window' : 'Add Window' }}
        </v-card-title>
        <v-card-text class="pa-6">
          <v-text-field v-model="windowForm.name" label="Name (EN)" variant="outlined" class="mb-3" />
          <v-text-field v-model="windowForm.nameAr" label="الاسم (AR)" variant="outlined" dir="rtl" class="mb-3" />
          <v-text-field v-model="windowForm.clinicId" label="Clinic ID (optional)" variant="outlined" class="mb-3" />
          <v-switch v-model="windowForm.isReception" label="Reception window" color="primary" hide-details />
        </v-card-text>
        <v-card-actions class="pa-4 pt-0">
          <v-spacer />
          <v-btn variant="text" @click="windowDialog = false">Cancel</v-btn>
          <v-btn color="primary" :loading="saving" @click="saveWindow">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Status Dialog -->
    <v-dialog v-model="statusDialog" max-width="420" persistent>
      <v-card rounded="lg">
        <v-card-title class="bg-secondary text-white pa-4">
          {{ statusForm.id ? 'Edit Status' : 'Add Status' }}
        </v-card-title>
        <v-card-text class="pa-6">
          <v-text-field v-model="statusForm.name" label="Name (EN)" variant="outlined" class="mb-3" />
          <v-text-field v-model="statusForm.nameAr" label="الاسم (AR)" variant="outlined" dir="rtl" class="mb-3" />
          <v-text-field v-model.number="statusForm.sorting" label="Sort Order" type="number"
            variant="outlined" hint="Lower = earlier in workflow" />
        </v-card-text>
        <v-card-actions class="pa-4 pt-0">
          <v-spacer />
          <v-btn variant="text" @click="statusDialog = false">Cancel</v-btn>
          <v-btn color="secondary" :loading="saving" @click="saveStatus">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <!-- Request Type Dialog -->
    <v-dialog v-model="rtDialog" max-width="420" persistent>
      <v-card rounded="lg">
        <v-card-title class="bg-accent text-white pa-4">
          {{ rtForm.id ? 'Edit Request Type' : 'Add Request Type' }}
        </v-card-title>
        <v-card-text class="pa-6">
          <v-text-field v-model="rtForm.name" label="Name (EN)" variant="outlined" class="mb-3" />
          <v-text-field v-model="rtForm.nameAr" label="الاسم (AR)" variant="outlined" dir="rtl" />
        </v-card-text>
        <v-card-actions class="pa-4 pt-0">
          <v-spacer />
          <v-btn variant="text" @click="rtDialog = false">Cancel</v-btn>
          <v-btn color="accent" :loading="saving" @click="saveRt">Save</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </v-container>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { useQueueStore } from '@/stores/queue'

const route   = useRoute()
const store   = useQueueStore()
const queueId = Number(route.params.id)
const tab     = ref('windows')
const saving  = ref(false)

const statusColors = ['success', 'warning', 'primary', 'info', 'error']
function statusColor(sorting: number) {
  return statusColors[(sorting - 1) % statusColors.length] ?? 'grey'
}

async function reload() { await store.getQueueDetails(queueId) }
onMounted(reload)

// ── Window ─────────────────────────────────────────────────────────────────
const windowDialog = ref(false)
const windowForm   = ref({ id: 0, queueId, name: '', nameAr: '', clinicId: '', isReception: false, isActive: true, orgId: 1 })

function openWindowDialog(w?: any) {
  windowForm.value = w
    ? { id: w.id, queueId, name: w.name ?? '', nameAr: w.nameAr ?? '', clinicId: w.clinicId ?? '', isReception: w.isReception, isActive: w.isActive, orgId: 1 }
    : { id: 0, queueId, name: '', nameAr: '', clinicId: '', isReception: false, isActive: true, orgId: 1 }
  windowDialog.value = true
}

async function saveWindow() {
  saving.value = true
  try { await store.addUpdateWindow(windowForm.value); windowDialog.value = false; await reload() }
  finally { saving.value = false }
}

async function delWindow(id: number) {
  if (!confirm('Remove this window?')) return
  await store.deleteWindow(id); await reload()
}

// ── Status ──────────────────────────────────────────────────────────────────
const statusDialog = ref(false)
const statusForm   = ref({ id: 0, queueId, name: '', nameAr: '', sorting: 1, isActive: true })

function openStatusDialog(s?: any) {
  const nextSort = (store.currentQueue?.statuses?.length ?? 0) + 1
  statusForm.value = s
    ? { id: s.id, queueId, name: s.name ?? '', nameAr: s.nameAr ?? '', sorting: s.sorting, isActive: s.isActive }
    : { id: 0, queueId, name: '', nameAr: '', sorting: nextSort, isActive: true }
  statusDialog.value = true
}

async function saveStatus() {
  saving.value = true
  try { await store.addUpdateStatus(statusForm.value); statusDialog.value = false; await reload() }
  finally { saving.value = false }
}

async function delStatus(id: number) {
  if (!confirm('Remove this status?')) return
  await store.deleteStatus(id); await reload()
}

// ── Request Type ────────────────────────────────────────────────────────────
const rtDialog = ref(false)
const rtForm   = ref({ id: 0, queueId, name: '', nameAr: '', isActive: true })

function openRtDialog(r?: any) {
  rtForm.value = r
    ? { id: r.id, queueId, name: r.name ?? '', nameAr: r.nameAr ?? '', isActive: r.isActive }
    : { id: 0, queueId, name: '', nameAr: '', isActive: true }
  rtDialog.value = true
}

async function saveRt() {
  saving.value = true
  try { await store.addUpdateRequestType(rtForm.value); rtDialog.value = false; await reload() }
  finally { saving.value = false }
}

async function delRt(id: number) {
  if (!confirm('Remove this request type?')) return
  await store.deleteRequestType(id); await reload()
}
</script>
