import { onUnmounted } from 'vue'
import * as signalR from '@microsoft/signalr'
import { ElNotification } from 'element-plus'
import { useAuthStore } from '../stores/auth'
import { useResponseStore } from '../stores/response'
import type { FormResponse } from '../types/form'

let connection: signalR.HubConnection | null = null

export function useSignalR() {
  const authStore = useAuthStore()
  const responseStore = useResponseStore()

  async function connect(tenantId: string) {
    if (connection?.state === signalR.HubConnectionState.Connected) return

    connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/responses', {
        accessTokenFactory: () => authStore.accessToken ?? '',
      })
      .withAutomaticReconnect()
      .build()

    connection.on('NewResponse', (response: FormResponse) => {
      responseStore.addResponse(response)
      ElNotification({
        title: 'New Response',
        message: `Submitted at ${new Date(response.submittedAt).toLocaleTimeString()}`,
        type: 'success',
        duration: 4000,
        position: 'bottom-right',
      })
    })

    await connection.start()
    await connection.invoke('JoinTenantGroup', tenantId)
  }

  async function disconnect(tenantId: string) {
    if (!connection) return
    await connection.invoke('LeaveTenantGroup', tenantId).catch(() => {})
    await connection.stop()
    connection = null
  }

  onUnmounted(() => {
    connection?.stop()
  })

  return { connect, disconnect }
}
