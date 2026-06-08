// src/types/Job.ts
export enum JobStatus {
  Draft = 0,
  Published = 1,
  Closed = 2
}

export interface Job {
  id: string
  companyId: string
  title: string
  description?: string
  requirement?: string
  benefit?: string
  salaryMin?: number
  salaryMax?: number
  location?: string
  experienceYear?: number
  quantity?: number
  expiredDate: string
  viewCount: number
  status: JobStatus
  isHidden: boolean
  isDeleted: boolean
  createdAt: string
  updatedAt?: string
}

export enum ApplicationStatus {
  Pending = 0,
  Reviewing = 1,
  Interview = 2,
  Accepted = 3,
  Rejected = 4
}
