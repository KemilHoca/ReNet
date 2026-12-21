import type { Salon, SalonInput } from '../types'
import { api } from './client'

export function getSalons() {
  return api.get<Salon[]>('/salons')
}

export function getSalonByPort(port: string) {
  return api.get<Salon>(`/salons/resolve-port/${port}`)
}

export function createSalon(input: SalonInput) {
  return api.post<Salon>('/salons', input)
}

export function updateSalon(id: number, input: SalonInput) {
  return api.put<Salon>(`/salons/${id}`, input)
}

export function deleteSalon(id: number) {
  return api.delete(`/salons/${id}`)
}

export function startSalonHost(id: number) {
  return api.post<Salon>(`/salons/${id}/start-host`)
}
