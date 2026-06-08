export interface CompanyResponse {
  id: string
  name: string
  logoUrl?: string
  website?: string
  address?: string
  description?: string
  employeeCount?: number
  isVerified: boolean
  isDisabled: boolean
  ownerName: string
  createdAt: string
}

export interface CompanyDetailResponse extends CompanyResponse {
  totalJobs: number
}

export interface CreateCompanyRequest {
  name: string
  description?: string
  website?: string
  address?: string
  employeeCount?: number
}

export type UpdateCompanyRequest = CreateCompanyRequest
