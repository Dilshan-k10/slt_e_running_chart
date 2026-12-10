import { PERMISSIONS } from '../types/permission'
import type { User } from '../types/user'

export const MOCK_USERS = {
  superUser: {
    serviceNumber: '990001',
    name: 'Test Super User',
    accessLevel: 'superUser',
    permissions: [...PERMISSIONS],
  },
  viewOnly: {
    serviceNumber: '990002',
    name: 'Test View Only',
    accessLevel: 'viewOnly',
    permissions: ['viewRunningChart', 'viewReports', 'statusReport', 'viewApprovingOfficers', 'viewHelp'],
  },
  dailyApprover: {
    serviceNumber: '990003',
    name: 'Test Daily Approver',
    accessLevel: 'normalUser',
    permissions: [
      'approveDailyTrips',
      'manualTrips',
      'fuelReconcile',
      'viewRunningChart',
      'viewApprovingOfficers',
      'viewHelp',
    ],
  },
  monthlyApprover: {
    serviceNumber: '990004',
    name: 'Test Monthly Approver',
    accessLevel: 'normalUser',
    permissions: [
      'approveMonthlyTrips',
      'manualTrips',
      'fuelReconcile',
      'viewRunningChart',
      'viewApprovingOfficers',
      'viewHelp',
    ],
  },
  executiveOfficer: {
    serviceNumber: '990005',
    name: 'Test Executive Officer',
    accessLevel: 'normalUser',
    permissions: [
      'approveDailyTrips',
      'approveMonthlyTrips',
      'manualTrips',
      'removeTripData',
      'removeMonthlySummary',
      'fuelReconcile',
      'viewRunningChart',
      'viewApprovingOfficers',
      'viewHelp',
    ],
  },
  tripRemover: {
    serviceNumber: '990007',
    name: 'Test Trip Remover',
    accessLevel: 'normalUser',
    permissions: ['removeTripData', 'viewRunningChart', 'viewApprovingOfficers', 'viewHelp'],
  },
  summaryRemover: {
    serviceNumber: '990008',
    name: 'Test Summary Remover',
    accessLevel: 'normalUser',
    permissions: ['removeMonthlySummary', 'viewRunningChart', 'viewApprovingOfficers', 'viewHelp'],
  },
  noAccess: {
    serviceNumber: '990006',
    name: 'Test No Access',
    accessLevel: 'normalUser',
    permissions: ['viewHelp'],
  },
} satisfies Record<string, User>

export type MockUserKey = keyof typeof MOCK_USERS

export const MOCK_USER_KEYS = Object.keys(MOCK_USERS) as MockUserKey[]

export const isMockUserKey = (value: unknown): value is MockUserKey =>
  typeof value === 'string' && Object.hasOwn(MOCK_USERS, value)
