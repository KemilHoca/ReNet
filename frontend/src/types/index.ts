// Backend DTO'larının TypeScript karşılıkları

export type RentalStatus = 'Active' | 'Paused' | 'AwaitingPayment' | 'Completed' | 'Cancelled'
export type PaymentStatus = 'None' | 'Paid' | 'Debt'
export type PaymentMethod = 'Cash' | 'Card'
export type SettlementOption = 'Cash' | 'Card' | 'Debt'
export type ComputerStatus = 'Off' | 'InUse' | 'Paused'

export interface CurrentUser {
  username: string
  mustChangePassword: boolean
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
}

export interface Salon {
  id: number
  name: string
  salonType: string
  address: string
  port: number
  description: string
  computerCount: number
  isHostRunning: boolean
}

export interface SalonInput {
  name: string
  salonType: string
  address: string
  description: string
}

export interface Rental {
  id: number
  computerId: number
  computerName: string
  computerArchived: boolean
  customerId: number
  customerName: string
  customerArchived: boolean
  salonId: number
  salonName: string
  salonPort: number
  salonArchived: boolean
  hourlyRate: number
  status: RentalStatus
  paymentStatus: PaymentStatus
  startedAt: string
  endedAt: string | null
  elapsedMilliseconds: number
  billableSeconds: number
  liveAmount: number
  totalAmount: number | null
  isLocked: boolean
  lastRestartedAt: string | null
}

export interface Computer {
  id: number
  salonId: number
  salonName: string
  name: string
  processor: string
  ram: string
  gpu: string
  storage: string
  location: string
  hourlyRate: number
  sortOrder: number
  simulationUrl: string
  isSimulationAvailable: boolean
  status: ComputerStatus
  openRental: Rental | null
}

export interface ComputerInput {
  salonId: number
  name: string
  processor: string
  ram: string
  gpu: string
  storage: string
  location: string
  hourlyRate: number
}

export interface Customer {
  id: number
  firstName: string
  lastName: string
  phone: string | null
  createdAt: string
  totalDebt: number
  rentalCount: number
  hasOpenRental: boolean
}

export interface CustomerInput {
  firstName: string
  lastName: string
  phone: string | null
}

export interface PaymentAllocation {
  rentalId: number
  computerName: string
  salonName: string
  startedAt: string
  amount: number
}

export interface Payment {
  id: number
  customerId: number
  customerName: string
  method: PaymentMethod
  totalAmount: number
  isDebtPayment: boolean
  paidAt: string
  allocations: PaymentAllocation[]
}

export interface CustomerDebt {
  customerId: number
  customerName: string
  totalDebt: number
  rentals: Rental[]
}

export interface SalonDistribution {
  salonId: number
  salonName: string
  totalComputers: number
  inUseComputers: number
  pausedComputers: number
  offComputers: number
}

export interface DashboardSummary {
  totalComputers: number
  inUseComputers: number
  offComputers: number
  pausedComputers: number
  todayBilled: number
  todayCollected: number
  todayCash: number
  todayCard: number
  outstandingDebt: number
  salons: SalonDistribution[]
}

export interface ReportSummary {
  totalBilled: number
  totalCollected: number
  cashCollected: number
  cardCollected: number
  pendingDebt: number
  rentalCount: number
  totalSeconds: number
}

export interface RevenuePoint {
  period: string
  totalBilled: number
  totalCollected: number
  cashCollected: number
  cardCollected: number
}

export interface ComputerUsage {
  computerId: number
  computerName: string
  salonName: string
  isArchived: boolean
  rentalCount: number
  totalSeconds: number
  totalBilled: number
  usagePercent: number
}

export interface Settings {
  defaultHourlyRate: number
}
