import { defineConfig, loadEnv } from 'vite';
import react from '@vitejs/plugin-react';

// https://vitejs.dev/config/
export default defineConfig(({ mode }) => {
  const env = loadEnv(mode, process.cwd(), '');

  const moviesApiHost = env.VITE_MOVIES_API_HOST;
  const paymentsApiHost = env.VITE_PAYMENTS_API_HOST;

  return {
    plugins: [react()],
    server: {
      port: 5173,         // تثبيت البورت
      strictPort: true,   // إذا كان مشغول، لا يغيره، بل يطيك error
      proxy: {
        '/api/movies': {
          target: moviesApiHost,
          changeOrigin: true,
          secure: false,
        },
        '/api/movieshows': {
          target: moviesApiHost,
          changeOrigin: true,
          secure: false,
        },
        '/api/seats': {
          target: moviesApiHost,
          changeOrigin: true,
          secure: false,
        },
        '/api/reservations': {
          target: paymentsApiHost,
          changeOrigin: true,
          secure: false,
        },
        '/api/payments': {
          target: paymentsApiHost,
          changeOrigin: true,
          secure: false,
        },
      },
    },
  };
});
