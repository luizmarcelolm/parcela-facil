import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  // react(): suporte a JSX/React. tailwindcss(): gera as classes do Tailwind v4.
  plugins: [react(), tailwindcss()],
})
