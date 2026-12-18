import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import { apiLogger } from './api-logger.js'

export default defineConfig({
  plugins: [react()],
  server: {
    fs: { deny: ['.env', '.env.*', '*.{crt,pem}', '**/.git/**', '**/logs/**', '**/*.jsonl'] },
    watch: { ignored: ['**/logs/**'] },
    proxy: {
      '/api/v1': {
        target: process.env.API_URL || 'http://localhost:5214',
        changeOrigin: true,
        ...apiLogger(process.env.API_LOG_DIR || 'logs'),
      },
    },
  },
})

