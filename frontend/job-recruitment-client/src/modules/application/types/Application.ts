export type ApplicationStatusLabel = 'Pending' | 'Reviewing' | 'Interview' | 'Accepted' | 'Rejected'

export interface ApplicationResponse {
  id: string
  jobId: string
  jobTitle: string
  companyName: string
  companyLogoUrl?: string
  cvId: string
  cvFileName: string
  coverLetter?: string
  status: ApplicationStatusLabel
  appliedAt: string
  updatedAt?: string
}

export interface ApplicantResponse {
  id: string
  candidateId: string
  candidateFullName: string
  candidateEmail: string
  candidateAvatarUrl?: string
  cvId: string
  cvFileName: string
  cvFileUrl: string
  coverLetter?: string
  status: ApplicationStatusLabel
  appliedAt: string
  updatedAt?: string
}

export interface ApplyJobRequest {
  jobId: string
  cvId: string
  coverLetter?: string
}
