import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Yönetim paneli her zaman 5173'te açılır; port doluysa sessizce başka porta geçmez.
const adminServer = { host: 'localhost', port: 5173, strictPort: true }

export default defineConfig({
  plugins: [react()],
  server: adminServer,
  preview: adminServer,
})
