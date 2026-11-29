import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from '@tailwindcss/vite'

/* The dev server stays on port 5173, the only address the API's CORS policy allows.
   strictPort stops Vite moving to another port, where every API call would be refused.
   allowedHosts lets a VS Code forwarded port (a *.devtunnels.ms address) reach the dev server, so the client can
   be opened on a phone or tablet. Vite refuses unknown host names otherwise. It affects only the dev server. */
export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: { port: 5173, strictPort: true, allowedHosts: ['.devtunnels.ms'] },
  preview: { port: 5173, strictPort: true },
})
