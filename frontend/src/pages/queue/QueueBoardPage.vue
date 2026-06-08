<template>
  <v-container fluid>
    <!-- Header -->
    <v-row align="center" class="mb-3">
      <v-col>
        <v-btn variant="text" color="grey" size="small" to="/queue" class="mb-1">
          <v-icon start>mdi-arrow-left</v-icon> Queues
        </v-btn>
        <div class="text-h5 font-weight-bold text-primary">
          {{ store.currentQueue?.queue?.nameAr || 'Queue Board' }}
        </div>
      </v-col>
      <v-col cols="auto" class="d-flex gap-2">
        <v-text-field v-model="search" density="compact" label="Search MRN / Ticket"
          prepend-inner-icon="mdi-magnify" variant="outlined" hide-details style="width:220px" clearable />
        <v-btn-group rounded="lg" density="compact">
          <v-btn :color="filterStatus === null ? 'primary' : ''" @click="filterStatus = null">All</v-btn>
          <v-btn v-for="s in statuses" :key="s.id"
            :color="filterStatus === s.id ? 'primary' : ''"
            @click="filterStatus = filterStatus === s.id ? null : s.id">
            {{ s.nameAr || s.name }}
          </v-btn>
        </v-btn-group>
        <v-btn icon :loading="refreshing" @click="refresh">
          <v-icon>mdi-refresh</v-icon>
        </v-btn>
      </v-col>
    </v-row>

    <!-- Stats row -->
    <v-row dense class="mb-3">
      <v-col v-for="s in statuses" :key="s.id" cols="6" sm="3" md="2">
        <v-card variant="tonal" :color="statusColor(s.sorting)" rounded="lg" class="text-center pa-2">
          <div class="text-h4 font-weight-black">{{ countByStatus(s.id) }}</div>
          <div class="text-caption">{{ s.nameAr || s.name }}</div>
        </v-card>
      </v-col>
      <v-col cols="6" sm="3" md="2">
        <v-card variant="tonal" color="grey" rounded="lg" class="text-center pa-2">
          <div class="text-h4 font-weight-black">{{ filteredPatients.length }}</div>
          <div class="text-caption">Showing</div>
        </v-card>
      </v-col>
    </v-row>

    <!-- Patient table -->
    <v-card rounded="lg" elevation="1">
      <v-data-table
        :headers="headers"
        :items="filteredPatients"
        :loading="refreshing"
        density="comfortable"
        hover
        item-value="id">

        <template #item.randomId="{ item }">
          <v-chip color="primary" size="small" label class="font-weight-bold">
            {{ item.randomId }}
          </v-chip>
        </template>

        <template #item.queueStatusId="{ item }">
          <v-chip :color="statusColor(statusSortingById(item.queueStatusId))" size="small">
            {{ item.queueStatusName || item.queueStatusId }}
          </v-chip>
        </template>

        <template #item.clinicId="{ item }">
          <span class="text-body-2">{{ item.clinicId || '—' }}</span>
        </template>

        <template #item.arrivalTime="{ item }">
          <span class="text-body-2">{{ formatTime(item.arrivalTime) }}</span>
          <div class="text-caption text-grey">{{ timeAgo(item.arrivalTime) }}</div>
        </template>

        <template #item.actions="{ item }">
          <div class="d-flex gap-1">
            <!-- Call patient -->
            <v-btn icon size="x-small" color="success" variant="tonal"
              @click="doCall(item)">
              <v-icon>mdi-bullhorn</v-icon>
              <v-tooltip activator="parent">Call Patient</v-tooltip>
            </v-btn>
            <!-- Advance status -->
            <v-btn icon size="x-small" color="primary" variant="tonal"
              @click="doAdvance(item)">
              <v-icon>mdi-arrow-right-circle</v-icon>
              <v-tooltip activator="parent">Advance Status</v-tooltip>
            </v-btn>
            <!-- Remove -->
            <v-btn icon size="x-small" color="error" variant="tonal"
              @click="doRemove(item)">
              <v-icon>mdi-close-circle</v-icon>
              <v-tooltip activator="parent">Remove from Queue</v-tooltip>
            </v-btn>
          </div>
        </template>

        <template #no-data>
          <div class="text-center py-8 text-grey">
            <v-icon size="48" color="grey-lighten-2">mdi-account-off</v-icon>
            <div class="mt-2">No patients in queue today.</div>
          </div>
        </template>
      </v-data-table>
    </v-card>

    <!-- Windows sidebar -->
    <v-card class="mt-4" rounded="lg" elevation="1">
      <v-card-title class="pa-4">
        <v-icon class="mr-2">mdi-desktop-mac</v-icon> Windows
      </v-card-title>
      <v-row class="pa-3" dense>
        <v-col v-for="w in store.currentQueue?.windows ?? []" :key="w.id"
          cols="6" sm="4" md="3" lg="2">
          <v-card variant="outlined" class="text-center pa-3" rounded="lg">
            <v-icon :color="w.assignedEmployee ? 'success' : 'grey'" class="mb-1">
              mdi-desktop-mac
            </v-icon>
            <div class="text-caption font-weight-bold">{{ w.nameAr || w.name }}</div>
            <div class="text-caption text-grey text-truncate">
              {{ w.assignedEmployee || 'Unassigned' }}
            </div>
            <v-btn size="x-small" variant="tonal" color="primary" class="mt-2"
              @click="doAssign(w.id)">
              Assign Me
            </v-btn>
          </v-card>
        </v-col>
        <v-col v-if="!store.currentQueue?.windows?.length" cols="12">
          <div class="text-caption text-grey pa-2">No windows configured.</div>
        </v-col>
      </v-row>
    </v-card>
  </v-container>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import { useQueueStore } from '@/stores/queue'

const route   = useRoute()
const store   = useQueueStore()
const queueId = Number(route.params.id)

const search       = ref('')
const filterStatus = ref<number | null>(null)
const refreshing   = ref(false)
let timer = 0

const statuses = computed(() =>
  [...(store.currentQueue?.statuses ?? [])].sort((a, b) => a.sorting - b.sorting))

const statusMap = computed(() => {
  const m = new Map<number, any>()
  statuses.value.forEach(s => m.set(s.id, s))
  return m
})

function statusSortingById(id: number) {
  return statusMap.value.get(id)?.sorting ?? 1
}

const statusColors = ['success', 'warning', 'primary', 'info', 'secondary']
function statusColor(sorting: number) {
  return statusColors[(sorting - 1) % statusColors.length] ?? 'grey'
}

function countByStatus(statusId: number) {
  return store.patients.filter(p => p.queueStatusId === statusId).length
}

const filteredPatients = computed(() => {
  let list = store.patients
  if (filterStatus.value !== null)
    list = list.filter(p => p.queueStatusId === filterStatus.value)
  if (search.value) {
    const q = search.value.toLowerCase()
    list = list.filter(p =>
      p.randomId?.toLowerCase().includes(q) ||
      p.mrn?.toLowerCase().includes(q) ||
      p.nationalId?.toLowerCase().includes(q))
  }
  return [...list].sort((a, b) =>
    new Date(a.arrivalTime).getTime() - new Date(b.arrivalTime).getTime())
})

const headers = [
  { title: 'Ticket', key: 'randomId', width: 100 },
  { title: 'MRN', key: 'mrn' },
  { title: 'Status', key: 'queueStatusId' },
  { title: 'Clinic', key: 'clinicId' },
  { title: 'Arrival', key: 'arrivalTime' },
  { title: 'Actions', key: 'actions', sortable: false, width: 120 }
]

function formatTime(dt: string) {
  return new Date(dt).toLocaleTimeString('en-SA', { hour: '2-digit', minute: '2-digit' })
}

function timeAgo(dt: string) {
  const mins = Math.floor((Date.now() - new Date(dt).getTime()) / 60000)
  if (mins < 1) return 'just now'
  if (mins < 60) return `${mins}m ago`
  return `${Math.floor(mins / 60)}h ${mins % 60}m ago`
}

async function refresh() {
  refreshing.value = true
  await Promise.all([
    store.getTodayPatients(queueId),
    store.getQueueDetails(queueId)
  ])
  refreshing.value = false
}

async function doCall(p: any) {
  await store.callPatient(p.id)
  await store.getTodayPatients(queueId)
}

async function doAdvance(p: any) {
  await store.updateStatus(p.id)
  await store.getTodayPatients(queueId)
}

async function doRemove(p: any) {
  if (!confirm(`Remove ticket ${p.randomId} from queue?`)) return
  await store.removePatient(p.id)
  await store.getTodayPatients(queueId)
}

async function doAssign(windowId: number) {
  await store.assignEmployee(windowId)
  await store.getQueueDetails(queueId)
}

onMounted(() => { refresh(); timer = window.setInterval(refresh, 15000) })
onUnmounted(() => clearInterval(timer))
</script>

<style scoped>
.gap-1 { gap: 4px; }
.gap-2 { gap: 8px; }
</style>
