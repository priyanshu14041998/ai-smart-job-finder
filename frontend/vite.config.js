import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    strictPort: true,
    // Same origin for the browser: no CORS setup, and the SameSite=Strict refresh cookie just works.
    proxy: { '/api': 'http://localhost:5080' },
  },
})
