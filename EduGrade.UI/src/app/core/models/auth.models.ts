export interface User {
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  role: 'Admin' | 'Teacher' | 'Student';
  studentNumber?: number;
}

export interface LoginResponse {
  token: string;
  refreshToken: string;
  username: string;
  email: string;
  firstName: string;
  lastName: string;
  role: 'Admin' | 'Teacher' | 'Student';
  studentNumber?: number;
}
