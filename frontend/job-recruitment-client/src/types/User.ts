// src/types/User.ts
export interface User {
  id: string
  email: string
  fullName: string
  phoneNumber?: string
  avatarUrl?: string
  isActive: boolean
  roleName: string
  createdAt: string
}
