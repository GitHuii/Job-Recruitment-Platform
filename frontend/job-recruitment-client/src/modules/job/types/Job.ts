import type { SkillResponse } from '@/modules/profile/types/Profile'
import type { CompanyResponse } from '@/modules/company/types/Company'

export enum JobStatus {
  Draft = 0,
  Published = 1,
  Closed = 2
}

export interface JobResponse {
  id: string
  title: string
  location?: string
  salaryMin?: number
  salaryMax?: number
  experienceYear: number
  status: JobStatus
  isHidden: boolean
  expiredDate: string
  viewCount: number
  createdAt: string
  companyId: string
  companyName: string
  companyLogoUrl?: string
  isCompanyVerified: boolean
  skills: SkillResponse[]
  isFavorite?: boolean
}

export interface JobDetailResponse extends JobResponse {
  description?: string
  requirement?: string
  benefit?: string
  quantity?: number
  company: CompanyResponse
}

export interface CreateJobRequest {
  companyId: string
  title: string
  description?: string
  requirement?: string
  benefit?: string
  salaryMin?: number
  salaryMax?: number
  location?: string
  experienceYear: number
  quantity?: number
  expiredDate: string
  skillIds?: number[]
}

export type UpdateJobRequest = Omit<CreateJobRequest, 'companyId'>

export interface JobSearchRequest {
  page?: number
  pageSize?: number
  keyword?: string
  location?: string
  skillId?: number
  salaryMin?: number
  salaryMax?: number
  experienceYear?: number
  sort?: 'newest' | 'salary_desc' | 'salary_asc' | 'most_viewed'
}
