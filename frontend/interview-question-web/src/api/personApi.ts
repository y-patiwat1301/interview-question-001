import type {
  CreatePersonRequest,
  CreatePersonResponse,
} from '../types/person'

const API_BASE_URL = 'http://localhost:5171/api'

export async function createPerson(
  request: CreatePersonRequest
): Promise<CreatePersonResponse> {

  const response = await fetch(
    `${API_BASE_URL}/Person`,
    {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(request),
    }
  )

  if (!response.ok) {
    const text = await response.text()

    throw new Error(text)
  }

  return await response.json()
}