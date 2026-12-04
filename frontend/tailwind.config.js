/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{ts,tsx}'],
  theme: {
    extend: {
      colors: {
        navy: '#172033',
        brand: '#2563eb',
      },
    },
  },
  plugins: [],
}
