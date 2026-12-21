import type { ComputerUsage, CustomerDebt, DashboardSummary, ReportSummary, RevenuePoint } from '../types'
import { api } from './client'

export type RevenueGroup = 'daily' | 'weekly' | 'monthly'

export function getDashboardSummary() {
  return api.get<DashboardSummary>('/dashboard/getSummary')
}

export function getReportSummary(from: string, to: string) {
  return api.get<ReportSummary>(`/reports/getSummary?from=${from}&to=${to}`)
}

export function getRevenue(from: string, to: string, groupBy: RevenueGroup) {
  return api.get<RevenuePoint[]>(`/reports/getRevenue?from=${from}&to=${to}&groupBy=${groupBy}`)
}

export function getComputerUsage(from: string, to: string) {
  return api.get<ComputerUsage[]>(`/reports/getComputerUsage?from=${from}&to=${to}`)
}

export function getDebts() {
  return api.get<CustomerDebt[]>('/reports/getDebts')
}
