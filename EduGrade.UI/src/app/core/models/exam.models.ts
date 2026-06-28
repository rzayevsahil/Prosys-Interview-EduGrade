export interface Exam {
  id: number;
  lessonId: number;
  lessonCode: string;
  lessonName: string;
  studentId: number;
  studentNumber: number;
  studentFirstName: string;
  studentLastName: string;
  examDate: string;
  score: number;
  createdAt: string;
  updatedAt?: string;
}