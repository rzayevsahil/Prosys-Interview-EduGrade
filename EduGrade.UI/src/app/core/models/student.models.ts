export interface Student {
  id: number;
  number: number;
  firstName: string;
  lastName: string;
  grade: number;
  applicationUserId?: number;
  createdAt: string;
  updatedAt?: string;
}