const STORAGE_KEY = 'erc.returnTo'

export const toSafeReturnPath = (value: unknown): string | null =>
  typeof value === 'string' && value.startsWith('/') && !value.startsWith('//') && !value.startsWith('/\\')
    ? value
    : null

export function saveReturnTo(path: string) {
  const safePath = toSafeReturnPath(path)
  try {
    if (safePath) window.sessionStorage.setItem(STORAGE_KEY, safePath)
    else window.sessionStorage.removeItem(STORAGE_KEY)
  } catch {
    return
  }
}

export function readReturnTo(): string | null {
  try {
    return toSafeReturnPath(window.sessionStorage.getItem(STORAGE_KEY))
  } catch {
    return null
  }
}

export function clearReturnTo() {
  try {
    window.sessionStorage.removeItem(STORAGE_KEY)
  } catch {
    return
  }
}
