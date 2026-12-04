import axios from 'axios'

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5101/api',
  headers: {
    'Content-Type': 'application/json',
  },
})
