import { defineStore } from 'pinia'
import { ref } from 'vue'
import api from '@/utils/api'

export const useQueueStore = defineStore('queue', () => {
  const queues       = ref<any[]>([])
  const currentQueue = ref<any>(null)
  const patients     = ref<any[]>([])
  const loading      = ref(false)
  const error        = ref<string | null>(null)
  const success      = ref<string | null>(null)

  // ── helpers ───────────────────────────────────────────────────────────
  function setLoading(v: boolean) { loading.value = v }
  function setError(msg: string)  { error.value = msg }
  function setSuccess(msg: string){ success.value = msg; setTimeout(() => { success.value = null }, 3000) }
  function clearError()            { error.value = null }

  // ── Queues ─────────────────────────────────────────────────────────────
  async function getAllQueues() {
    setLoading(true); clearError()
    try { const { data } = await api.get('Queue/AllQueues'); queues.value = data }
    catch (e: any) { setError(e.message) }
    finally { setLoading(false) }
  }

  async function getQueueDetails(id: number, clinicIds?: string[], isReception?: boolean) {
    setLoading(true); clearError()
    try {
      const params = new URLSearchParams()
      clinicIds?.forEach(c => params.append('clinicIds', c))
      if (isReception !== undefined) params.append('isReception', String(isReception))
      const { data } = await api.get(`Queue/Queue/${id}?${params}`)
      currentQueue.value = data
    } catch (e: any) { setError(e.message) }
    finally { setLoading(false) }
  }

  async function addUpdateQueue(model: any) {
    const { data } = await api.post('Queue/Queue', model)
    if (data?.isValid) setSuccess('Queue saved successfully')
    else setError(data?.message ?? 'Failed to save queue')
    return data
  }

  async function deleteQueue(id: number) {
    const { data } = await api.delete(`Queue/Queue/${id}`)
    if (data?.isValid) setSuccess('Queue deactivated')
    return data
  }

  async function toggleQueueActive(id: number) {
    const { data } = await api.patch(`Queue/Queue/${id}/toggle`)
    if (data?.isValid) setSuccess(data.message)
    return data
  }

  // ── Statuses ───────────────────────────────────────────────────────────
  async function addUpdateStatus(model: any) {
    const { data } = await api.post('Queue/QueueStatus', model)
    if (data?.isValid) setSuccess('Status saved')
    else setError(data?.message ?? 'Failed')
    return data
  }

  async function deleteStatus(id: number) {
    const { data } = await api.delete(`Queue/QueueStatus/${id}`)
    if (data?.isValid) setSuccess('Status removed')
    return data
  }

  // ── Request Types ──────────────────────────────────────────────────────
  async function addUpdateRequestType(model: any) {
    const { data } = await api.post('Queue/QueueRequestType', model)
    if (data?.isValid) setSuccess('Request type saved')
    else setError(data?.message ?? 'Failed')
    return data
  }

  async function deleteRequestType(id: number) {
    const { data } = await api.delete(`Queue/QueueRequestType/${id}`)
    if (data?.isValid) setSuccess('Request type removed')
    return data
  }

  // ── Windows ────────────────────────────────────────────────────────────
  async function addUpdateWindow(model: any) {
    const { data } = await api.post('Queue/QueueWindow', model)
    if (data?.isValid) setSuccess('Window saved')
    else setError(data?.message ?? 'Failed')
    return data
  }

  async function deleteWindow(id: number) {
    const { data } = await api.delete(`Queue/QueueWindow/${id}`)
    if (data?.isValid) setSuccess('Window removed')
    return data
  }

  async function assignEmployee(windowId: number) {
    const { data } = await api.post(`Queue/AssignEmployeeToRoom/${windowId}`)
    if (data?.isValid) setSuccess('You are assigned to this window')
    return data
  }

  // ── Patients ───────────────────────────────────────────────────────────
  async function getTodayPatients(queueId: number, clinicIds?: string[]) {
    setLoading(true)
    try {
      const params = new URLSearchParams()
      clinicIds?.forEach(c => params.append('clinicIds', c))
      const { data } = await api.get(`Queue/TodayPatients/${queueId}?${params}`)
      patients.value = data.queuePatients ?? []
    } catch (e: any) { setError(e.message) }
    finally { setLoading(false) }
  }

  async function checkDuplicate(nationalId: string, queueId: number): Promise<boolean> {
    try {
      const { data } = await api.get(`Queue/CheckDuplicate?nationalId=${nationalId}&queueId=${queueId}`)
      return data?.isDuplicate ?? false
    } catch { return false }
  }

  async function addPatient(model: any) {
    const { data } = await api.post('Queue/QueuePatient', model)
    if (data?.isValid) setSuccess(`Patient added — ticket: ${data.message}`)
    else setError(data?.arMessage ?? data?.message ?? 'Failed to add patient')
    return data
  }

  async function updatePatient(model: any) {
    const { data } = await api.put('Queue/QueuePatient', model)
    if (data?.isValid) setSuccess('Patient updated')
    else setError(data?.message ?? 'Failed')
    return data
  }

  async function removePatient(patientId: number) {
    const { data } = await api.delete(`Queue/QueuePatient/${patientId}`)
    if (data?.isValid) setSuccess('Patient removed from queue')
    return data
  }

  async function updateStatus(patientId: number) {
    const { data } = await api.post(`Queue/UpdateStatus/${patientId}`)
    return data
  }

  async function callPatient(patientId: number) {
    const { data } = await api.post(`Queue/CallPatient/${patientId}`)
    if (data?.isValid) setSuccess(`Patient called: ${data.message}`)
    return data
  }

  async function registerClinicPatient(model: { nationalId: string; queueId: number; orgId?: number }) {
    const { data } = await api.post('ClinicQueue/ClinicQueuePatient', model)
    if (data?.isValid) setSuccess(`Added to queue — ticket: ${data.randomId}`)
    else setError(data?.arMessage ?? data?.message ?? 'Registration failed')
    return data
  }

  async function getQueueLog(queueId: number) {
    const { data } = await api.get(`Queue/QueueLog/${queueId}`)
    return data
  }

  return {
    queues, currentQueue, patients, loading, error, success,
    getAllQueues, getQueueDetails,
    addUpdateQueue, deleteQueue, toggleQueueActive,
    addUpdateStatus, deleteStatus,
    addUpdateRequestType, deleteRequestType,
    addUpdateWindow, deleteWindow, assignEmployee,
    getTodayPatients, checkDuplicate, addPatient, updatePatient, removePatient,
    updateStatus, callPatient, registerClinicPatient, getQueueLog,
    clearError
  }
})
