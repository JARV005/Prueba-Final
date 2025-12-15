import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react({
    jsxRuntime: 'automatic' // <-- AGREGAR ESTO
  })],
  server: {
    port: 3000,
    proxy: {
      '/api': {
        target: 'http://localhost:5281',
        changeOrigin: true,
        secure: false,
      }
    }
  }
})