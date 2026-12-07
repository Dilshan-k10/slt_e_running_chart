export const normalizeSearchText = (text: string): string => text.toLowerCase().replace(/[^\p{L}\p{N}]/gu, '')

export function findMatch(label: string, query: string): [start: number, end: number] | null {
  const normalizedQuery = normalizeSearchText(query)
  if (!normalizedQuery) return null

  let normalizedLabel = ''
  const sourceIndex: number[] = []
  for (let index = 0; index < label.length; index += 1) {
    const normalizedChar = normalizeSearchText(label[index])
    normalizedLabel += normalizedChar
    for (let count = 0; count < normalizedChar.length; count += 1) sourceIndex.push(index)
  }

  const start = normalizedLabel.indexOf(normalizedQuery)
  if (start < 0) return null
  return [sourceIndex[start], sourceIndex[start + normalizedQuery.length - 1] + 1]
}
