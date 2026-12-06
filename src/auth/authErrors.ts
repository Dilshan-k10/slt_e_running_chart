import { AuthError } from '@azure/msal-browser'

const CANCELLED_CODES = new Set(['user_cancelled', 'access_denied'])

export function describeAuthError(reason: unknown): string {
  if (reason instanceof AuthError) {
    if (CANCELLED_CODES.has(reason.errorCode)) return 'Sign-in was cancelled. Please try again.'
    const detail = (reason.errorMessage || reason.errorCode).split(/\r?\n/)[0].trim()
    return `Microsoft sign-in failed: ${detail}`
  }
  if (reason instanceof Error && reason.message) return `Sign-in failed: ${reason.message}`
  return 'Sign-in failed. Please try again.'
}
