// src/constants/roles.ts
export const ROLES = {
  Admin: 'Admin',
  Employer: 'Employer',
  Candidate: 'Candidate',
} as const

export type Role = (typeof ROLES)[keyof typeof ROLES]
