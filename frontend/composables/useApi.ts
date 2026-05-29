import { messages, translateApiErrors, translateApiMessage } from '~/composables/useMessages'

export interface Category {
  id: number
  name: string
  description?: string | null
}

export interface Product {
  id: number
  name: string
  description?: string | null
  price: number
  categoryId: number
  category: Category
}

export interface ApiErrorResponse {
  message?: string
  errors?: Record<string, string[]>
}

export function useApiBase() {
  const config = useRuntimeConfig()
  return config.public.apiBase as string
}

export async function apiFetch<T>(path: string, options: Parameters<typeof $fetch>[1] = {}) {
  const base = useApiBase()
  return $fetch<T>(`${base}${path}`, options)
}

export function extractErrorMessage(error: unknown): string {
  const fetchError = error as { data?: ApiErrorResponse; statusMessage?: string; message?: string }

  if (fetchError.data?.message) {
    return translateApiMessage(fetchError.data.message)
  }

  if (fetchError.data?.errors) {
    return translateApiErrors(fetchError.data.errors)
  }

  return fetchError.statusMessage || fetchError.message || messages.common.unexpectedError
}

export function isValidName(name: string): boolean {
  return name.trim().length >= 5
}
