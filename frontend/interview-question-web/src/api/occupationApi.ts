import type { Occupation } from '../types/occupation'

const API_BASE_URL = 'http://localhost:5171/api'

export async function getOccupations(): Promise<Occupation[]> {
  const response = await fetch(
    `${API_BASE_URL}/Occupation`
  )

  if (!response.ok) {
    throw new Error('Failed to load occupations')
  }

  return await response.json()
}