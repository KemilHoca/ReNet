import type { Salon, SalonInput } from '../types'
import { api } from './client'

export function getSalons() {
  return api.get<Salon[]>('/salons/getSalons')
}

export function getSalonByPort(port: string) {
  return api.get<Salon>(`/salons/getResolvePort/${port}`)
}

export function createSalon(input: SalonInput) {
  return api.post<Salon>('/salons/postSalon', input)
}

export function updateSalon(id: number, input: SalonInput) {
  return api.put<Salon>(`/salons/${id}/putSalon`, input)
}

export function deleteSalon(id: number) {
  return api.delete(`/salons/${id}/deleteSalon`)
}

export function startSalonHost(id: number) {
  return api.post<Salon>(`/salons/${id}/postStartHost`)
}
