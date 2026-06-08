// src/utils/formatCurrency.ts
export function formatVND(amount: number): string {
  return new Intl.NumberFormat('vi-VN', {
    style: 'currency',
    currency: 'VND',
    minimumFractionDigits: 0
  }).format(amount)
}

export function formatSalaryRange(min?: number, max?: number): string {
  if (!min && !max) return 'Negotiable'
  if (!min) return `Up to ${formatVND(max!)}`
  if (!max) return `From ${formatVND(min)}`
  return `${formatVND(min)} – ${formatVND(max)}`
}
