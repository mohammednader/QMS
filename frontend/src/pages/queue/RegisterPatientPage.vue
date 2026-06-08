<template>
  <v-container max-width="640">
    <div class="text-h5 font-weight-bold text-primary mb-1">
      <v-icon class="mr-2">mdi-account-plus</v-icon> Register Patient
    </div>
    <div class="text-body-2 text-grey mb-6">Add a patient to the queue directly or via HIS.</div>

    <!-- Mode toggle -->
    <v-btn-group rounded="lg" class="mb-6" density="comfortable">
      <v-btn :color="mode === 'his' ? 'primary' : ''" @click="mode = 'his'">
        <v-icon start>mdi-hospital-building</v-icon> HIS Lookup
      </v-btn>
      <v-btn :color="mode === 'manual' ? 'primary' : ''" @click="mode = 'manual'">
        <v-icon start>mdi-pencil</v-icon> Manual
      </v-btn>
    </v-btn-group>

    <!-- ── Result card ──────────────────────────────────────────────── -->
    <template v-if="result">
      <v-card :color="result.isValid ? 'success' : 'error'" theme="dark" rounded="xl" class="pa-6 text-center mb-4">
        <v-icon size="56" class="mb-3">
          {{ result.isValid ? 'mdi-check-decagram' : 'mdi-close-octagon' }}
        </v-icon>
        <div class="text-h5 font-weight-bold">{{ result.isValid ? result.arMessage || 'Added to queue' : result.message }}</div>
        <template v-if="result.isValid">
          <div class="text-h2 font-weight-black my-3">{{ result.randomId || result.message }}</div>
          <div v-if="result.mrn" class="text-body-2 opacity-80">MRN: {{ result.mrn }}</div>
          <div v-if="result.clinicNameAr" class="text-body-2 opacity-80 mt-1">
            {{ result.clinicNameAr }} — {{ result.doctorNameAr }}
          </div>
        </template>
      </v-card>
      <v-btn block variant="outlined" @click="reset">
        <v-icon start>mdi-refresh</v-icon> Register Another
      </v-btn>
    </template>

    <!-- ── HIS mode ─────────────────────────────────────────────────── -->
    <v-card v-else-if="mode === 'his'" elevation="2" rounded="lg" class="pa-6">
      <v-alert v-if="duplicateWarning" type="warning" class="mb-4" density="compact">
        ⚠ This patient may already be in the queue today.
      </v-alert>

      <v-select v-model="form.queueId" :items="queueItems" label="Queue *"
        item-title="label" item-value="id" variant="outlined" class="mb-4" />

      <v-text-field v-model="form.nationalId" label="National ID *"
        prepend-inner-icon="mdi-card-account-details" variant="outlined" class="mb-4"
        :loading="checkingDuplicate" @blur="onNidBlur" />

      <v-select v-model="form.orgId"
        :items="[{ title: 'Jubail (1)', value: 1 }, { title: 'Yanbu (2)', value: 2 }]"
        item-title="title" item-value="value" label="Organization"
        variant="outlined" class="mb-6" />

      <v-btn block color="primary" size="large" :loading="store.loading"
        :disabled="!form.nationalId || !form.queueId" @click="registerHIS">
        <v-icon start>mdi-hospital-building</v-icon> Register via HIS
      </v-btn>
    </v-card>

    <!-- ── Manual mode ──────────────────────────────────────────────── -->
    <v-card v-else elevation="2" rounded="lg" class="pa-6">
      <v-alert v-if="duplicateWarning" type="warning" class="mb-4" density="compact">
        ⚠ This patient may already be in the queue today.
      </v-alert>

      <v-row dense>
        <v-col cols="12">
          <v-select v-model="manualForm.queueId" :items="queueItems" label="Queue *"
            item-title="label" item-value="id" variant="outlined"
            @update:model-value="onQueueChange" />
        </v-col>
        <v-col cols="6">
          <v-text-field v-model="manualForm.nationalId" label="National ID"
            variant="outlined" :loading="checkingDuplicate" @blur="onNidBlurManual" />
        </v-col>
        <v-col cols="6">
          <v-text-field v-model="manualForm.mrn" label="MRN" variant="outlined" />
        </v-col>
        <v-col cols="12">
          <v-select v-model="manualForm.queueStatusId"
            :items="statusItems" item-title="label" item-value="id"
            label="Status" variant="outlined" />
        </v-col>
        <v-col cols="12">
          <v-select v-model="manualForm.queueRequestTypeId"
            :items="requestTypeItems" item-title="label" item-value="id"
            label="Request Type" variant="outlined" />
        </v-col>
        <v-col cols="12">
          <v-text-field v-model="manualForm.clinicId" label="Clinic ID (optional)"
            variant="outlined" />
        </v-col>
      </v-row>

      <v-btn block color="primary" size="large" :loading="store.loading"
        :disabled="!manualForm.queueId" @click="registerManual" class="mt-4">
        <v-icon start>mdi-account-check</v-icon> Add to Queue
      </v-btn>
    </v-card>
  </v-container>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useQueueStore } from '@/stores/queue'
import api from '@/utils/api'

const store = useQueueStore()

const mode   = ref<'his' | 'manual'>('his')
const result = ref<any>(null)

const duplicateWarning   = ref(false)
const checkingDuplicate  = ref(false)
const currentStatuses    = ref<any[]>([])
const currentRequestTypes = ref<any[]>([])

const form = ref({ nationalId: '', queueId: 0, orgId: 1 })
const manualForm = ref({
  queueId: 0, nationalId: '', mrn: '',
  queueStatusId: 0, queueRequestTypeId: 0, clinicId: ''
})

const queueItems = computed(() => store.queues.filter(q => q.isActive).map(q => ({
  id: q.id, label: q.nameAr || q.name
})))

const statusItems = computed(() =>
  currentStatuses.value.map(s => ({ id: s.id, label: s.nameAr || s.name })))

const requestTypeItems = computed(() =>
  currentRequestTypes.value.map(r => ({ id: r.id, label: r.nameAr || r.name })))

async function onQueueChange(queueId: number) {
  if (!queueId) return
  try {
    const { data } = await api.get(`Queue/QueueRequestStatus/${queueId}`)
    currentStatuses.value     = data.statuses ?? []
    currentRequestTypes.value = data.requestTypes ?? []
    if (currentStatuses.value.length) manualForm.value.queueStatusId = currentStatuses.value[0].id
    if (currentRequestTypes.value.length) manualForm.value.queueRequestTypeId = currentRequestTypes.value[0].id
  } catch {}
}

async function checkDuplicate(nid: string, queueId: number) {
  if (!nid || !queueId) return
  checkingDuplicate.value = true
  duplicateWarning.value = await store.checkDuplicate(nid, queueId)
  checkingDuplicate.value = false
}

async function onNidBlur() {
  await checkDuplicate(form.value.nationalId, form.value.queueId)
}

async function onNidBlurManual() {
  await checkDuplicate(manualForm.value.nationalId, manualForm.value.queueId)
}

async function registerHIS() {
  result.value = await store.registerClinicPatient(form.value)
}

async function registerManual() {
  result.value = await store.addPatient(manualForm.value)
}

function reset() {
  result.value = null
  duplicateWarning.value = false
  form.value = { nationalId: '', queueId: form.value.queueId, orgId: form.value.orgId }
  manualForm.value = { ...manualForm.value, nationalId: '', mrn: '' }
}

onMounted(() => store.getAllQueues())
</script>
