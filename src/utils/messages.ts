export const plural = (count: number, word: string): string => `${count} ${word}${count === 1 ? '' : 's'}`

export const errorMessage = (reason: unknown): string => (reason instanceof Error ? reason.message : 'Something went wrong.')
