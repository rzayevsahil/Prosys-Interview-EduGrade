import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { Register } from './features/auth/register/register';
import { Dashboard } from './features/dashboard/dashboard';
import { Lessons } from './features/lessons/lessons';
import { Students } from './features/students/students';
import { Teachers } from './features/teachers/teachers';
import { Exams } from './features/exams/exams';
import { Logs } from './features/logs/logs';
import { Profile } from './features/profile/profile';
import { authGuard } from './core/guards/auth.guard';

import { NotFound } from './features/not-found/not-found';

export const routes: Routes = [
  { path: 'auth/login', component: Login },
  { path: 'auth/register', component: Register },
  { path: 'dashboard', component: Dashboard, canActivate: [authGuard] },
  { path: 'profile', component: Profile, canActivate: [authGuard] },
  { path: 'lessons', component: Lessons, canActivate: [authGuard], data: { permission: 'Lesson.View' } },
  { path: 'students', component: Students, canActivate: [authGuard], data: { permission: 'Student.View' } },
  { path: 'teachers', component: Teachers, canActivate: [authGuard], data: { permission: 'Teacher.View' } },
  { path: 'exams', component: Exams, canActivate: [authGuard], data: { permission: 'Exam.View' } },
  { path: 'logs', component: Logs, canActivate: [authGuard], data: { permission: 'Logs.View' } },
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: '**', component: NotFound }
];
