<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { getOccupations } from '../api/occupationApi'
import { createPerson } from '../api/personApi'
import type { Occupation } from '../types/occupation'
import type { CreatePersonRequest } from '../types/person'

interface PersonForm {
  firstName: string
  lastName: string
  email: string
  phone: string
  profile: File | null
  birthDay: string
  occupation: string
  sex: string
}

interface FormErrors {
  firstName?: string
  lastName?: string
  email?: string
  phone?: string
  profile?: string
  birthDay?: string
  occupation?: string
  sex?: string
}

const form = ref<PersonForm>({
  firstName: '',
  lastName: '',
  email: '',
  phone: '',
  profile: null,
  birthDay: '',
  occupation: '',
  sex: '',
})

const errors = ref<FormErrors>({})

const profileInput = ref<HTMLInputElement | null>(null)

const isSaving = ref(false)

const occupations = ref<Occupation[]>([])

const loadingOccupation = ref(false)

const occupationError = ref('')

const profileBase64 = ref('')

/**
 * Email validation
 */
function isValidEmail(email: string): boolean {
  return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)
}

/**
 * Phone validation
 *
 * รองรับ:
 * 0812345678
 * 081-234-5678
 * 02-123-4567
 */
function isValidPhone(phone: string): boolean {
  return /^(0\d{1,2})-?\d{3,4}-?\d{4}$/.test(phone)
}

/**
 * Birth Day validation
 *
 * ต้องเป็น DD/MM/YYYY
 * เช่น 11/08/2026
 */
function isValidBirthDay(value: string): boolean {
  const match = value.match(/^(\d{2})\/(\d{2})\/(\d{4})$/)

  if (!match) {
    return false
  }

  const day = Number(match[1])
  const month = Number(match[2])
  const year = Number(match[3])

  if (month < 1 || month > 12) {
    return false
  }

  const date = new Date(year, month - 1, day)

  return (
    date.getFullYear() === year &&
    date.getMonth() === month - 1 &&
    date.getDate() === day
  )
}

/**
 * Validate form
 */
function validateForm(): FormErrors {
  const validationErrors: FormErrors = {}

  if (!form.value.firstName.trim()) {
    validationErrors.firstName = 'Please provide First Name'
  }

  if (!form.value.lastName.trim()) {
    validationErrors.lastName = 'Please provide Last Name'
  }

  if (!form.value.email.trim()) {
    validationErrors.email = 'Please provide Email'
  } else if (!isValidEmail(form.value.email)) {
    validationErrors.email = 'Please provide a valid Email'
  }

  if (!form.value.phone.trim()) {
    validationErrors.phone = 'Please provide Phone'
  } else if (!isValidPhone(form.value.phone)) {
    validationErrors.phone = 'Please provide a valid Phone'
  }

  if (!form.value.profile) {
    validationErrors.profile = 'Please select a Profile'
  }

  if (!form.value.birthDay.trim()) {
    validationErrors.birthDay = 'Please provide Birth Day'
  } else if (!isValidBirthDay(form.value.birthDay)) {
    validationErrors.birthDay =
      'Please provide a valid Birth Day (DD/MM/YYYY)'
  }

  if (!form.value.occupation) {
    validationErrors.occupation = 'Please select an Occupation'
  }

  if (!form.value.sex) {
    validationErrors.sex = 'Please select Sex'
  }

  return validationErrors
}

/**
 * Validate while user leaves input
 */
function validateField(field: keyof PersonForm) {
  const validationErrors = validateForm()

  if (validationErrors[field]) {
    errors.value[field] = validationErrors[field]
  } else {
    delete errors.value[field]
  }
}

/**
 * Profile file selected
 */
function onProfileSelected(event: Event) {
  const target = event.target as HTMLInputElement

  const file = target.files?.[0] ?? null

  form.value.profile = file

  if (!file) {
    profileBase64.value = ''
  }

  validateField('profile')
}

function fileToBase64(file: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader()

    reader.onload = () => {
      if (typeof reader.result === 'string') {
        resolve(reader.result)
      } else {
        reject(new Error('Cannot convert file to Base64'))
      }
    }

    reader.onerror = () => {
      reject(new Error('Cannot read profile file'))
    }

    reader.readAsDataURL(file)
  })
}

/**
 * Open file browser
 */
function browseProfile() {
  profileInput.value?.click()
}

/**
 * Save
 */
async function save() {
  errors.value = validateForm()

  if (Object.keys(errors.value).length > 0) {
    return
  }

  isSaving.value = true

  try {
    // แปลง Profile เป็น Base64
    if (!form.value.profile) {
      errors.value.profile = 'Please select a Profile'
      return
    }

    profileBase64.value = await fileToBase64(
      form.value.profile
    )

    // สร้าง Request
    const request: CreatePersonRequest = {
      firstName: form.value.firstName,
      lastName: form.value.lastName,
      email: form.value.email,
      phone: form.value.phone,
      profileBase64: profileBase64.value,
      birthDay: form.value.birthDay,
      occupationId: Number(form.value.occupation),
      sex: form.value.sex === 'Male' ? 'M' : 'F',
    }

    // เรียก Backend
    const result = await createPerson(request)

    // แสดงผล
    alert(
      `save data success\nID: ${result.id}`
    )

    // Clear หลัง Save สำเร็จ
    clearForm()

  } catch (error) {
    console.error(error)

    alert(
      error instanceof Error
        ? error.message
        : 'Cannot save data'
    )

  } finally {
    isSaving.value = false
  }
}

const datePicker = ref<HTMLInputElement | null>(null)

function openDatePicker() {
  datePicker.value?.showPicker()
}

function onDateSelected(event: Event) {
  const target = event.target as HTMLInputElement

  // กรณีกด Clear ใน Calendar
  if (!target.value) {
    form.value.birthDay = ''
    delete errors.value.birthDay

    return
  }

  const [year, month, day] = target.value.split('-')

  form.value.birthDay = `${day}/${month}/${year}`

  validateField('birthDay')
}

async function loadOccupations() {
  loadingOccupation.value = true
  occupationError.value = ''

  try {
    occupations.value = await getOccupations()
  } catch (error) {
    console.error(error)

    occupationError.value =
      'ไม่สามารถโหลดข้อมูล Occupation ได้'
  } finally {
    loadingOccupation.value = false
  }
}

/**
 * Clear form
 *
 * Question 05
 * เมื่อกด Clear ต้องล้างข้อมูลทั้งหมด
 */
function clearForm() {
  form.value = {
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    profile: null,
    birthDay: '',
    occupation: '',
    sex: '',
  }

  profileBase64.value = ''

  errors.value = {}

  // Clear file input
  if (profileInput.value) {
    profileInput.value.value = ''
  }

  // Clear date picker
  if (datePicker.value) {
    datePicker.value.value = ''
  }
}

onMounted(() => {
  loadOccupations()
})
</script>

<template>
  <main class="question-page">
    <section class="question-container">

      <!-- Header -->
      <header class="question-header">
        <div>
          <span class="question-label">
            INTERVIEW QUESTION 005
          </span>

          <h1>IT 04-5</h1>
        </div>

        <RouterLink
          to="/"
          class="back-button"
        >
          ← Back
        </RouterLink>
      </header>

      <!-- Form -->
      <form
        class="person-form"
        @submit.prevent="save"
      >

        <!-- First Name -->
        <div class="form-group">
          <label for="firstName">
            First Name
          </label>

          <input
            id="firstName"
            v-model="form.firstName"
            type="text"
            autocomplete="given-name"
            :class="{ 'input-error': errors.firstName }"
            @blur="validateField('firstName')"
          />

          <span
            v-if="errors.firstName"
            class="error-message"
          >
            {{ errors.firstName }}
          </span>
        </div>

        <!-- Last Name -->
        <div class="form-group">
          <label for="lastName">
            Last Name
          </label>

          <input
            id="lastName"
            v-model="form.lastName"
            type="text"
            autocomplete="family-name"
            :class="{ 'input-error': errors.lastName }"
            @blur="validateField('lastName')"
          />

          <span
            v-if="errors.lastName"
            class="error-message"
          >
            {{ errors.lastName }}
          </span>
        </div>

        <!-- Email -->
        <div class="form-group">
          <label for="email">
            Email
          </label>

          <input
            id="email"
            v-model="form.email"
            type="email"
            autocomplete="email"
            placeholder=""
            :class="{ 'input-error': errors.email }"
            @blur="validateField('email')"
          />

          <span
            v-if="errors.email"
            class="error-message"
          >
            {{ errors.email }}
          </span>
        </div>

        <!-- Phone -->
        <div class="form-group">
          <label for="phone">
            Phone
          </label>

          <input
            id="phone"
            v-model="form.phone"
            type="tel"
            autocomplete="tel"
            :class="{ 'input-error': errors.phone }"
            @blur="validateField('phone')"
          />

          <span
            v-if="errors.phone"
            class="error-message"
          >
            {{ errors.phone }}
          </span>
        </div>

        <!-- Profile -->
        <div class="form-group">
          <label>
            Profile
          </label>

          <div
            class="file-input"
            :class="{ 'input-error': errors.profile }"
          >
            <input
              ref="profileInput"
              type="file"
              accept="image/*"
              @change="onProfileSelected"
            />

            <div class="file-name">
              {{
                form.profile
                  ? form.profile.name
                  : 'Please select profile'
              }}
            </div>

            <button
              type="button"
              class="browse-button"
              @click="browseProfile"
            >
              Browse
            </button>
          </div>

          <span
            v-if="errors.profile"
            class="error-message"
          >
            {{ errors.profile }}
          </span>
        </div>

        <!-- Birth Day -->
        <div class="form-group">
            <label for="birthDay">
                Birth Day
            </label>

            <div class="date-input-wrapper">
                <input
                id="birthDay"
                v-model="form.birthDay"
                type="text"
                placeholder="DD/MM/YYYY"
                maxlength="10"
                :class="{ 'input-error': errors.birthDay }"
                @blur="validateField('birthDay')"
                />

                <button
                type="button"
                class="calendar-button"
                @click="openDatePicker"
                >
                📅
                </button>

                <input
                ref="datePicker"
                type="date"
                class="hidden-date-picker"
                @change="onDateSelected"
                />
            </div>

            <span
                v-if="errors.birthDay"
                class="error-message"
            >
                {{ errors.birthDay }}
            </span>
            </div>

        <!-- Occupation -->
        <div class="form-group">
            <label for="occupation">
                Occupation
            </label>

            <select
                id="occupation"
                v-model="form.occupation"
                :disabled="loadingOccupation"
                :class="{ 'input-error': errors.occupation }"
                @change="validateField('occupation')"
            >
                <option value="">
                {{
                    loadingOccupation
                    ? 'Loading...'
                    : 'Please select occupation'
                }}
                </option>

                <option
                v-for="occupation in occupations"
                :key="occupation.id"
                :value="String(occupation.id)"
                >
                {{ occupation.name }}
                </option>
            </select>

            <span
                v-if="errors.occupation"
                class="error-message"
            >
                {{ errors.occupation }}
            </span>

            <span
                v-if="occupationError"
                class="error-message"
            >
                {{ occupationError }}
            </span>
        </div>

        <!-- Sex -->
        <div class="form-group sex-group">
          <label>
            Sex
          </label>

          <div class="radio-group">

            <label class="radio-option">
              <input
                v-model="form.sex"
                type="radio"
                value="Male"
                @change="validateField('sex')"
              />

              <span>Male</span>
            </label>

            <label class="radio-option">
              <input
                v-model="form.sex"
                type="radio"
                value="Female"
                @change="validateField('sex')"
              />

              <span>Female</span>
            </label>

          </div>

          <span
            v-if="errors.sex"
            class="error-message"
          >
            {{ errors.sex }}
          </span>
        </div>

        <!-- Buttons -->
        <div class="form-actions">

          <button
            type="submit"
            class="save-button"
            :disabled="isSaving"
          >
            {{ isSaving ? 'Saving...' : 'Save' }}
          </button>

          <button
            type="button"
            class="clear-button"
            @click="clearForm"
          >
            Clear
          </button>

        </div>

      </form>
    </section>
  </main>
</template>

<style scoped>
.question-page {
  min-height: 100vh;
  padding: 40px 20px;
  background: #f4f6f8;
}

.question-container {
  width: 66.6667%;
  max-width: 1000px;
  min-width: 700px;
  margin: 0 auto;
}

/* Header */

.question-header {
  display: flex;
  align-items: center;
  justify-content: space-between;

  margin-bottom: 20px;
  padding: 18px 22px;

  background: #4caf50;
  border-radius: 6px 6px 0 0;

  color: white;
}

.question-label {
  display: block;
  margin-bottom: 4px;

  font-size: 11px;
  font-weight: 600;
  letter-spacing: 1px;
  opacity: 0.9;
}

.question-header h1 {
  margin: 0;

  font-size: 22px;
  font-weight: 600;
}

.back-button {
  padding: 8px 14px;

  border: 1px solid rgba(255, 255, 255, 0.7);
  border-radius: 4px;

  color: white;
  text-decoration: none;

  font-size: 13px;
}

.back-button:hover {
  background: rgba(255, 255, 255, 0.12);
}

/* Form */

.person-form {
  display: grid;
  grid-template-columns: 1fr 1fr;
  column-gap: 40px;
  row-gap: 14px;

  padding: 30px 45px 25px;

  background: white;
  border: 1px solid #d8d8d8;
  border-top: none;
}

/* Form Group */

.form-group {
  min-width: 0;
}

.form-group label {
  display: block;
  margin-bottom: 5px;

  color: #333;
  font-size: 13px;
}

/* Input */

.form-group input[type='text'],
.form-group input[type='email'],
.form-group input[type='tel'],
.form-group select {
  width: 100%;
  height: 38px;

  padding: 0 10px;

  border: 1px solid #999;
  border-radius: 2px;

  background: white;

  color: #333;
  font-size: 13px;

  outline: none;
}

.form-group input:focus,
.form-group select:focus {
  border-color: #4caf50;
}

/* Error */

.input-error {
  border-color: #d32f2f !important;
}

.error-message {
  display: block;

  margin-top: 4px;

  color: #d32f2f;
  font-size: 11px;
}

/* File */

.file-input {
  display: flex;

  height: 38px;

  border: 1px solid #999;
  border-radius: 2px;

  overflow: hidden;
}

.file-input > input {
  display: none;
}

.file-name {
  flex: 1;

  display: flex;
  align-items: center;

  padding: 0 10px;

  color: #777;
  font-size: 13px;

  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
}

.browse-button {
  width: 65px;

  border: none;

  background: #8e8e8e;
  color: white;

  font-size: 12px;

  cursor: pointer;
}

.browse-button:hover {
  background: #757575;
}

/* Select */

.form-group select {
  cursor: pointer;
}

/* Sex */

.sex-group {
  grid-column: 1 / 2;
}

.radio-group {
  display: flex;
  align-items: center;
  gap: 30px;

  height: 38px;
}

.radio-option {
  display: flex !important;
  align-items: center;

  margin: 0 !important;

  cursor: pointer;
}

.radio-option input {
  width: 15px;
  height: 15px;

  margin: 0 7px 0 0;

  accent-color: #4caf50;
}

/* Buttons */

.form-actions {
  grid-column: 1 / 3;

  display: flex;
  justify-content: center;
  gap: 35px;

  margin-top: 15px;
}

.save-button,
.clear-button {
  width: 90px;
  height: 38px;

  border: none;
  border-radius: 5px;

  color: white;
  font-size: 13px;

  cursor: pointer;
}

.save-button {
  background: #7cb342;
}

.save-button:hover {
  background: #689f38;
}

.save-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.clear-button {
  background: #9e9e9e;
}

.clear-button:hover {
  background: #757575;
}

/* Responsive */

@media (max-width: 900px) {
  .question-container {
    width: 90%;
    min-width: 0;
  }
}

@media (max-width: 650px) {
  .question-page {
    padding: 20px 10px;
  }

  .question-container {
    width: 100%;
  }

  .person-form {
    grid-template-columns: 1fr;
    padding: 25px 20px;
  }

  .sex-group {
    grid-column: auto;
  }

  .form-actions {
    grid-column: auto;
  }

  .question-header {
    padding: 15px;
  }
}

.date-input-wrapper {
  position: relative;
  display: flex;
  width: 100%;
}

.date-input-wrapper > input[type='text'] {
  width: 100%;
  height: 38px;

  padding: 0 42px 0 10px;

  border: 1px solid #999;
  border-radius: 2px;

  font-size: 13px;
  outline: none;
}

.date-input-wrapper > input[type='text']:focus {
  border-color: #4caf50;
}

.calendar-button {
  position: absolute;
  right: 0;
  top: 0;

  width: 40px;
  height: 38px;

  border: none;
  background: transparent;

  cursor: pointer;

  font-size: 16px;
}

.calendar-button:hover {
  background: #f1f1f1;
}

.hidden-date-picker {
  position: absolute;
  width: 1px;
  height: 1px;
  opacity: 0;
  pointer-events: none;
}
</style>