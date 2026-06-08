export interface ProfileResponse {
  userId: string
  fullName: string
  email: string
  phoneNumber?: string
  avatarUrl?: string
  summary?: string
  education?: string
  experience?: string
  experienceYear: number
  expectedSalary?: number
  address?: string
  skills: SkillResponse[]
  cvs: CvResponse[]
}

export interface UpdateProfileRequest {
  fullName: string
  phoneNumber?: string
  summary?: string
  education?: string
  experience?: string
  experienceYear: number
  expectedSalary?: number
  address?: string
}

export interface CvResponse {
  id: string
  fileName: string
  fileUrl: string
  fileSize: number
  isDefault: boolean
  createdAt: string
}

export interface SkillResponse {
  id: number
  name: string
}
