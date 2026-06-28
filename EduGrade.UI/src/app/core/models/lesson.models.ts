export interface Lesson {
  id: number;
  code: string;
  name: string;
  grade: number;
  teacherFirstName: string;
  teacherLastName: string;
  teacherId?: number;
  createdAt: string;
  updatedAt?: string;
}