export interface CreatePersonRequest {
  firstName: string
  lastName: string
  email: string
  phone: string
  profileBase64: string
  birthDay: string
  occupationId: number
  sex: string
}

export interface CreatePersonResponse {
  id: number
  message: string
}