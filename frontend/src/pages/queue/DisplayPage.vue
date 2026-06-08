<template>
  <v-app theme="dark">
    <v-main class="display-bg">

      <!-- Header bar -->
      <div class="display-header d-flex align-center px-6">
        <div>
          <div class="text-h4 font-weight-bold text-white">
            {{ currentQueue?.nameAr || currentQueue?.name || 'Queue Display' }}
          </div>
          <div class="text-body-2 text-blue-lighten-3">
            {{ currentQueue?.description || '' }}
          </div>
        </div>
        <v-spacer />
        <div class="text-right">
          <div class="text-h4 font-weight-bold text-white font-mono">{{ clock }}</div>
          <div class="text-caption text-blue-lighten-3">{{ today }}</div>
        </div>
      </div>

      <!-- Gold divider -->
      <div class="gold-bar" />

      <v-container fluid class="pt-4">

        <!-- NOW SERVING section -->
        <div class="text-overline text-blue-lighten-3 px-2 mb-3" style="letter-spacing:4px">
          ▶  NOW SERVING  ◀
        </div>

        <v-row v-if="calledPatients.length" dense>
          <v-col v-for="p in calledPatients" :key="p.id" cols="6" sm="4" md="3" lg="2">
            <v-card
              :class="['called-card text-center pa-4', recentlyCalledIds.has(String(p.id)) ? 'newly-called' : '']"
              rounded="xl" elevation="12">
              <div class="text-caption text-blue-lighten-3 mb-1">رقم الدور · Ticket</div>
              <div class="ticket-number font-weight-black">{{ p.randomId }}</div>
              <v-divider class="my-2 border-opacity-30" />
              <div class="text-caption text-blue-lighten-2">
                {{ p.queueStatusName || 'Serving' }}
              </div>
              <div v-if="p.assignedWindow" class="text-caption text-blue-lighten-4 mt-1">
                <v-icon size="12">mdi-door</v-icon>
                {{ p.assignedWindow }}
              </div>
            </v-card>
          </v-col>
        </v-row>

        <div v-else class="text-center py-6 text-blue-grey-lighten-1">
          <v-icon size="48">mdi-account-clock-outline</v-icon>
          <div class="text-h6 mt-2">Waiting for first call…</div>
        </div>

        <!-- Divider -->
        <div class="gold-bar-thin my-5" />

        <!-- WAITING section -->
        <div class="d-flex align-center mb-3 px-2">
          <div class="text-overline text-blue-grey-lighten-1" style="letter-spacing:3px">
            ⏳  WAITING
          </div>
          <v-chip size="x-small" color="primary" class="ml-3">
            {{ waitingPatients.length }}
          </v-chip>
        </div>

        <v-row v-if="waitingPatients.length" dense>
          <v-col v-for="p in waitingPatients.slice(0, 12)" :key="p.id" cols="4" sm="3" md="2" lg="1">
            <v-card variant="outlined" class="text-center pa-2 waiting-card" rounded="lg">
              <div class="text-h5 font-weight-bold text-grey-lighten-2">{{ p.randomId }}</div>
            </v-card>
          </v-col>
        </v-row>
        <div v-else class="text-caption text-blue-grey px-2">No one waiting.</div>

      </v-container>

      <!-- Ticker at bottom -->
      <div class="display-footer d-flex align-center px-6">
        <v-icon color="yellow-darken-2" class="mr-2">mdi-volume-high</v-icon>
        <span class="text-caption text-grey-lighten-2">
          Last refresh: {{ lastRefresh }}  ·  Patients today: {{ patients.length }}
        </span>
        <v-spacer />
        <v-icon size="12" :color="online ? 'green' : 'red'" class="mr-1">mdi-circle</v-icon>
        <span class="text-caption" :class="online ? 'text-green' : 'text-red'">
          {{ online ? 'LIVE' : 'OFFLINE' }}
        </span>
      </div>

    </v-main>
  </v-app>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, onUnmounted } from 'vue'
import { useRoute } from 'vue-router'
import api from '@/utils/api'

const route   = useRoute()
const queueId = Number(route.params.queueId)

// ── State ──────────────────────────────────────────────────────────────────
const patients       = ref<any[]>([])
const currentQueue   = ref<any>(null)
const statuses       = ref<any[]>([])
const clock          = ref('')
const today          = ref('')
const lastRefresh    = ref('')
const online         = ref(true)
const recentlyCalledIds = ref<Set<string>>(new Set())

let patientTimer  = 0
let clockTimer    = 0
let detailsTimer  = 0

// Track previous latestUpdate per patient to detect changes
const prevUpdates = new Map<string, string>()

// ── Computed ───────────────────────────────────────────────────────────────
// Use status sorting: highest sort = completed; second-highest = serving; first = waiting
const serveStatusId = computed(() => {
  if (!statuses.value.length) return 2
  const sorted = [...statuses.value].sort((a, b) => b.sorting - a.sorting)
  return sorted[1]?.id ?? sorted[0]?.id ?? 2
})

const waitStatusId = computed(() => statuses.value[0]?.id ?? 1)

const calledPatients  = computed(() => patients.value.filter(p => p.queueStatusId === serveStatusId.value))
const waitingPatients = computed(() => patients.value.filter(p => p.queueStatusId === waitStatusId.value))

// ── Clock ──────────────────────────────────────────────────────────────────
function updateClock() {
  const now = new Date()
  clock.value = now.toLocaleTimeString('en-SA', { hour: '2-digit', minute: '2-digit', second: '2-digit' })
  today.value = now.toLocaleDateString('ar-SA', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' })
}

// ── Sound ──────────────────────────────────────────────────────────────────
function playCallChime() {
  try {
    const ctx = new (window.AudioContext || (window as any).webkitAudioContext)()

    // Tone sequence: two ascending notes like a hospital PA
    const tones = [
      { freq: 880, start: 0,    dur: 0.25 },  // A5
      { freq: 1047, start: 0.3, dur: 0.25 },  // C6
      { freq: 1319, start: 0.6, dur: 0.5  },  // E6 (hold)
    ]

    tones.forEach(({ freq, start, dur }) => {
      const osc  = ctx.createOscillator()
      const gain = ctx.createGain()
      osc.connect(gain)
      gain.connect(ctx.destination)
      osc.type = 'sine'
      osc.frequency.value = freq
      gain.gain.setValueAtTime(0, ctx.currentTime + start)
      gain.gain.linearRampToValueAtTime(0.35, ctx.currentTime + start + 0.02)
      gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + start + dur)
      osc.start(ctx.currentTime + start)
      osc.stop(ctx.currentTime + start + dur + 0.05)
    })
  } catch (e) {
    console.warn('Audio not available', e)
  }
}

// ── Data fetch ─────────────────────────────────────────────────────────────
async function fetchPatients() {
  try {
    const { data } = await api.get(`Queue/TodayPatients/${queueId}`)
    const incoming: any[] = data.queuePatients ?? []
    online.value = true

    // Detect changed patients (newly called)
    const newlyCalled: string[] = []
    incoming.forEach(p => {
      const key     = String(p.id)
      const prevUpd = prevUpdates.get(key)
      const curUpd  = String(p.latestUpdate)

      if (prevUpd && prevUpd !== curUpd && p.queueStatusId === serveStatusId.value) {
        newlyCalled.push(key)
      }
      prevUpdates.set(key, curUpd)
    })

    if (newlyCalled.length > 0) {
      playCallChime()
      // Flash the newly called cards for 4 seconds
      newlyCalled.forEach(id => recentlyCalledIds.value.add(id))
      setTimeout(() => {
        newlyCalled.forEach(id => recentlyCalledIds.value.delete(id))
      }, 4000)
    }

    patients.value = incoming
    lastRefresh.value = new Date().toLocaleTimeString()
  } catch {
    online.value = false
  }
}

async function fetchDetails() {
  try {
    const { data } = await api.get(`Queue/Queue/${queueId}`)
    currentQueue.value = data.queue
    statuses.value     = data.statuses ?? []
  } catch {}
}

// ── Lifecycle ──────────────────────────────────────────────────────────────
onMounted(async () => {
  updateClock()
  await fetchDetails()
  await fetchPatients()

  clockTimer   = window.setInterval(updateClock,    1000)
  patientTimer = window.setInterval(fetchPatients,  2000)   // fast poll
  detailsTimer = window.setInterval(fetchDetails,  30000)   // refresh queue meta every 30s
})

onUnmounted(() => {
  clearInterval(clockTimer)
  clearInterval(patientTimer)
  clearInterval(detailsTimer)
})
</script>

<style scoped>
.display-bg {
  background: linear-gradient(160deg, #0a1628 0%, #0d2044 60%, #0a1628 100%);
  min-height: 100vh;
}

.display-header {
  background: rgba(0, 50, 100, 0.6);
  padding: 16px 24px;
  border-bottom: 1px solid rgba(255,255,255,0.08);
}

.display-footer {
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  background: rgba(0, 20, 50, 0.9);
  padding: 8px 24px;
  border-top: 1px solid rgba(255,255,255,0.08);
  height: 36px;
}

.gold-bar {
  height: 3px;
  background: linear-gradient(90deg, transparent, #b8a050, #ffd700, #b8a050, transparent);
}

.gold-bar-thin {
  height: 1px;
  background: linear-gradient(90deg, transparent, #b8a050 30%, #b8a050 70%, transparent);
}

.called-card {
  background: linear-gradient(135deg, #003a80 0%, #004fa0 100%) !important;
  border: 1px solid rgba(100,160,255,0.3) !important;
  transition: all 0.3s ease;
}

.ticket-number {
  font-size: 3.5rem;
  line-height: 1;
  color: #ffffff;
  letter-spacing: -1px;
}

.waiting-card {
  border-color: rgba(255,255,255,0.15) !important;
}

.font-mono {
  font-family: 'Courier New', monospace;
}

/* Flash animation for newly called */
@keyframes callFlash {
  0%   { box-shadow: 0 0 0 0 rgba(255,215,0,0.8); transform: scale(1); }
  25%  { box-shadow: 0 0 30px 10px rgba(255,215,0,0.6); transform: scale(1.04); }
  50%  { box-shadow: 0 0 0 0 rgba(255,215,0,0); transform: scale(1); }
  75%  { box-shadow: 0 0 30px 10px rgba(255,215,0,0.4); transform: scale(1.04); }
  100% { box-shadow: 0 0 0 0 rgba(255,215,0,0); transform: scale(1); }
}

.newly-called {
  animation: callFlash 1s ease-in-out 2;
  border-color: #ffd700 !important;
}
</style>
