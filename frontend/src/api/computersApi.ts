import type { Computer, ComputerInput } from '../types'
import { api } from './client'

export function getComputers() {
  return api.get<Computer[]>('/computers/getComputers')
}

export function getSalonComputers(salonId: number) {
  return api.get<Computer[]>(`/computers/getComputers?salonId=${salonId}`)
}

export function getComputer(id: number) {
  return api.get<Computer>(`/computers/${id}/getComputer`)
}

export function createComputer(input: ComputerInput) {
  return api.post<Computer>('/computers/postComputer', input)
}

export function updateComputer(id: number, input: ComputerInput) {
  return api.put<Computer>(`/computers/${id}/putComputer`, input)
}

export function deleteComputer(id: number) {
  return api.delete(`/computers/${id}/deleteComputer`)
}

export function moveComputer(id: number, salonId: number) {
  return api.put<Computer>(`/computers/${id}/putMove`, { salonId })
}

export function reorderComputers(salonId: number, computerIds: number[]) {
  return api.put<void>('/computers/putReorder', { salonId, computerIds })
}

export function updateComputerPrices(computerIds: number[], hourlyRate: number) {
  return api.put<void>('/computers/putBulkPrice', { computerIds, hourlyRate })
}
