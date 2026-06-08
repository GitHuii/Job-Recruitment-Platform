// Global TypeScript types for the application

export interface ApiResponse<T> {
  success: boolean
  message: string
  data: T | null
}

export interface PaginationResponse<T> {
  items: T[]
  page: number
  pageSize: number
  totalItems: number
  totalPages: number
}
