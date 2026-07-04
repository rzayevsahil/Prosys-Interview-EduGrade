export interface ExamSession {
  id: number;
  lessonId: number;
  lessonCode: string;
  lessonName: string;
  examDate: string;
  title?: string;
  teacherName?: string;
  totalStudents: number;
  gradedStudents: number;
  averageScore?: number;
  studentScore?: number;
  createdAt: string;
  updatedAt?: string;
}

export interface ExamResult {
  id: number;
  examSessionId: number;
  studentId: number;
  studentNumber: number;
  studentFirstName: string;
  studentLastName: string;
  lessonCode: string;
  lessonName: string;
  examDate: string;
  sessionTitle?: string;
  score?: number;
}
