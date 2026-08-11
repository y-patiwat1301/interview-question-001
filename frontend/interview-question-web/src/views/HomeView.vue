<script setup lang="ts">
import { RouterLink } from 'vue-router'

interface Question {
  number: string
  code: string
  title: string
  description: string
}

const questions: Question[] = [
  {
    number: '01',
    code: 'IT 04-1',
    title: 'Question 01',
    description: 'สร้างหน้า IT 04-1 โดยก่อนการบันทึกข้อมูลจะมีการตรวจสอบเงื่อนไข',
  },
  {
    number: '02',
    code: 'IT 04-2',
    title: 'Question 02',
    description: 'ข้อมูล Occupation สามารถ Mockup Data Combo box ได้',
  },
  {
    number: '03',
    code: 'IT 04-3',
    title: 'Question 03',
    description: 'Profile เก็บข้อมูลเป็น Base64',
  },
  {
    number: '04',
    code: 'IT 04-4',
    title: 'Question 04',
    description: 'เมื่อทำการกด Save แล้วจะแสดง ID ข้อข้อมูลที่ถูกสร้างโดยฐานข้อมูล และขึ้นข้อความ save data success และทำการล้างข้อมูลที่ทำการกรอกออก',
  },
  {
    number: '05',
    code: 'IT 04-5',
    title: 'Question 05',
    description: 'เมื่อทำการกด Clear จะทำการล้างข้อมูลที่กรอกออก',
  },
]
</script>

<template>
  <main class="home-page">
    <section class="test-container">

      <!-- Header -->
      <header class="test-header">
        <div class="test-badge">
          TECHNICAL TEST
        </div>

        <h1>INTERVIEW QUESTION 001</h1>

        <p>
          Technical Skill Assessment
        </p>

        <div class="test-line"></div>

        <span class="question-count">
          5 Questions
        </span>
      </header>

      <!-- Question List -->
      <section class="question-grid">

        <RouterLink
          v-for="question in questions"
          :key="question.number"
          :to="`/question/${question.number}`"
          class="question-card"
        >
          <div class="question-number">
            {{ question.number }}
          </div>

          <div class="question-content">
            <span class="question-code">
              {{ question.code }}
            </span>

            <h2>
              {{ question.title }}
            </h2>

            <p>
              {{ question.description }}
            </p>
          </div>

          <div class="question-arrow">
            →
          </div>
        </RouterLink>

      </section>

      <!-- Footer -->
      <footer class="test-footer">
        <span>
          Interview Question 001
        </span>

        <span>
          Vue 3 · .NET 10
        </span>
      </footer>

    </section>
  </main>
</template>

<style scoped>
.home-page {
  min-height: 100vh;
  background: #f4f6f8;
  padding: 48px 20px;
}

.test-container {
  width: 66.6667%;
  max-width: 1000px;
  min-width: 700px;
  margin: 0 auto;
}

/* Header */

.test-header {
  text-align: center;
  margin-bottom: 36px;
}

.test-badge {
  display: inline-block;
  padding: 6px 14px;
  border-radius: 20px;
  background: #e8f5e9;
  color: #388e3c;
  font-size: 12px;
  font-weight: 700;
  letter-spacing: 1px;
  margin-bottom: 14px;
}

.test-header h1 {
  margin: 0;
  color: #263238;
  font-size: 30px;
  font-weight: 700;
  letter-spacing: 0.5px;
}

.test-header p {
  margin: 8px 0 18px;
  color: #78909c;
  font-size: 15px;
}

.test-line {
  width: 60px;
  height: 3px;
  background: #4caf50;
  margin: 0 auto 14px;
  border-radius: 3px;
}

.question-count {
  color: #90a4ae;
  font-size: 13px;
}

/* Question Grid */

.question-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 18px;
}

/* Card */

.question-card {
  position: relative;
  display: flex;
  align-items: center;
  min-height: 150px;
  padding: 24px;
  background: #ffffff;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  text-decoration: none;
  overflow: hidden;

  transition:
    transform 0.2s ease,
    box-shadow 0.2s ease,
    border-color 0.2s ease;
}

.question-card:hover {
  transform: translateY(-3px);
  border-color: #81c784;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.08);
}

/* Number */

.question-number {
  display: flex;
  align-items: center;
  justify-content: center;

  width: 52px;
  height: 52px;
  flex-shrink: 0;

  border-radius: 8px;
  background: #4caf50;
  color: #ffffff;

  font-size: 18px;
  font-weight: 700;
}

/* Content */

.question-content {
  margin-left: 18px;
  padding-right: 30px;
}

.question-code {
  display: block;
  margin-bottom: 5px;

  color: #66bb6a;
  font-size: 12px;
  font-weight: 700;
  letter-spacing: 0.5px;
}

.question-content h2 {
  margin: 0 0 6px;

  color: #263238;
  font-size: 17px;
  font-weight: 600;
}

.question-content p {
  margin: 0;

  color: #90a4ae;
  font-size: 13px;
  line-height: 1.5;
}

/* Arrow */

.question-arrow {
  position: absolute;
  right: 20px;

  color: #9e9e9e;
  font-size: 24px;

  transition:
    color 0.2s ease,
    transform 0.2s ease;
}

.question-card:hover .question-arrow {
  color: #4caf50;
  transform: translateX(4px);
}

/* Footer */

.test-footer {
  display: flex;
  justify-content: space-between;

  margin-top: 30px;
  padding-top: 18px;

  border-top: 1px solid #e0e0e0;

  color: #90a4ae;
  font-size: 12px;
}

/* Responsive */

@media (max-width: 900px) {
  .test-container {
    width: 90%;
    min-width: 0;
  }
}

@media (max-width: 650px) {
  .home-page {
    padding: 30px 15px;
  }

  .test-container {
    width: 100%;
  }

  .question-grid {
    grid-template-columns: 1fr;
  }

  .test-header h1 {
    font-size: 24px;
  }

  .test-footer {
    flex-direction: column;
    gap: 6px;
  }
}
</style>