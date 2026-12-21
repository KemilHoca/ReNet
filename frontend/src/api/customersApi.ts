import type { Customer, CustomerInput, Rental } from '../types'
import { api } from './client'

export function searchCustomers(search: string) {
  return api.get<Customer[]>(`/customers/getCustomers?search=${encodeURIComponent(search)}`)
}

export function findDuplicateCustomers(input: CustomerInput) {
  const query = new URLSearchParams({ firstName: input.firstName, lastName: input.lastName, phone: input.phone ?? '' })
  return api.get<Customer[]>(`/customers/getCheckDuplicate?${query}`)
}

export function createCustomer(input: CustomerInput, allowDuplicate: boolean) {
  return api.post<Customer>('/customers/postCustomer', { ...input, allowDuplicate })
}

export function updateCustomer(id: number, input: CustomerInput) {
  return api.put<Customer>(`/customers/${id}/putCustomer`, input)
}

export function deleteCustomer(id: number) {
  return api.delete(`/customers/${id}/deleteCustomer`)
}

export function getCustomerRentals(id: number) {
  return api.get<Rental[]>(`/customers/${id}/getRentals`)
}
