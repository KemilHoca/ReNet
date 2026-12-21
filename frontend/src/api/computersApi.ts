import type { Computer, ComputerInput } from '../types'
import { api } from './client'

export function getComputers() {
  return api.get<Computer[]>('/computers')
}

export function getSalonComputers(salonId: number) {
  return api.get<Computer[]>(`/computers?salonId=${salonId}`)
}

export function getComputer(id: number) {
  return api.get<Computer>(`/computers/${id}`)
}

export function createComputer(input: ComputerInput) {
  return api.post<Computer>('/computers', input)
}

export function updateComputer(id: number, input: ComputerInput) {
  return api.put<Computer>(`/computers/${id}`, input)
}

export function deleteComputer(id: number) {
  return api.delete(`/computers/${id}`)
}

export function moveComputer(id: number, salonId: number) {
  return api.put<Computer>(`/computers/${id}/move`, { salonId })
}

export function reorderComputers(salonId: number, computerIds: number[]) {
  return api.put<void>('/computers/reorder', { salonId, computerIds })
}

export function updateComputerPrices(computerIds: number[], hourlyRate: number) {
  return api.put<void>('/computers/bulk-price', { computerIds, hourlyRate })
}
