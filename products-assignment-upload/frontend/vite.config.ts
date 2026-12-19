import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Forward /api calls to the .NET API so the browser sees a single origin (no CORS setup needed).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: { '/api': 'http://localhost:5080' },
  },
});
