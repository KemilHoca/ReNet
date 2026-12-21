export const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5050/api'

const ADMIN_PORT = import.meta.env.VITE_ADMIN_PORT ?? '5173'

export const ADMIN_URL = `http://localhost:${ADMIN_PORT}`

/** Aynı derleme hem yönetim panelinde hem salon portlarında çalışır; farkı port belirler. */
export const isAdminPanel = window.location.port === ADMIN_PORT
