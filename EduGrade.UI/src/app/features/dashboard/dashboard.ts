import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthService } from '../../core/services/auth.service';
import { LessonService } from '../../core/services/lesson.service';
import { StudentService } from '../../core/services/student.service';
import { ExamService } from '../../core/services/exam.service';
import { LogService } from '../../core/services/log.service';
import { Lesson } from '../../core/models/lesson.models';
import { Student } from '../../core/models/student.models';
import { ExamSession, ExamResult } from '../../core/models/exam.models';
import { SystemLog } from '../../core/models/log.models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  readonly authService = inject(AuthService);
  private readonly lessonService = inject(LessonService);
  private readonly studentService = inject(StudentService);
  private readonly examService = inject(ExamService);
  private readonly logService = inject(LogService);

  // General Metrics
  totalStudents = signal(0);
  totalLessons = signal(0);
  totalExams = signal(0);
  averageScore = signal(0);

  // Student specific data
  studentProfile = signal<Student | null>(null);
  studentLessons = signal<Lesson[]>([]);
  studentExams = signal<ExamResult[]>([]);

  // Table lists
  recentExams = signal<ExamSession[]>([]);
  recentLogs = signal<SystemLog[]>([]);

  loading = signal(true);

  ngOnInit(): void {
    const role = this.authService.currentUser()?.role;

    if (role === 'Student') {
      this.loadStudentDashboard();
    } else {
      this.loadAdminTeacherDashboard();
    }
  }

  private loadStudentDashboard(): void {
    this.studentService.getMe().subscribe({
      next: (profile) => {
        this.studentProfile.set(profile);
        const studentId = profile.id;

        forkJoin({
          lessons: this.studentService.getStudentLessons(studentId).pipe(catchError(() => of([]))),
          exams: this.studentService.getStudentExams(studentId).pipe(catchError(() => of([])))
        }).subscribe({
          next: (data) => {
            this.studentLessons.set(data.lessons);
            this.studentExams.set(data.exams);

            if (data.exams.length > 0) {
              const gradedExams = data.exams.filter(e => e.score !== undefined && e.score !== null);
              if (gradedExams.length > 0) {
                const total = gradedExams.reduce((sum, exam) => sum + (exam.score || 0), 0);
                this.averageScore.set(parseFloat((total / gradedExams.length).toFixed(2)));
              } else {
                this.averageScore.set(0);
              }
            } else {
              this.averageScore.set(0);
            }
            this.loading.set(false);
          },
          error: () => {
            this.loading.set(false);
          }
        });
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  private loadAdminTeacherDashboard(): void {
    forkJoin({
      students: this.studentService.getStudents({ pageNumber: 1, pageSize: 1 }).pipe(catchError(() => of({ totalCount: 0 }))),
      lessons: this.lessonService.getLessons({ pageNumber: 1, pageSize: 1 }).pipe(catchError(() => of({ totalCount: 0 }))),
      exams: this.examService.getSessions({ pageNumber: 1, pageSize: 100, sortBy: 'createdAt', sortDirection: 'desc' }).pipe(catchError(() => of({ totalCount: 0, items: [] as ExamSession[] }))),
      logs: this.authService.hasPermission('Logs.View')
        ? this.logService.getLogs({ pageNumber: 1, pageSize: 5, sortBy: 'timestamp', sortDirection: 'desc' }).pipe(catchError(() => of({ items: [] as SystemLog[] })))
        : of({ items: [] as SystemLog[] })
    }).subscribe({
      next: (data) => {
        this.totalStudents.set(data.students.totalCount);
        this.totalLessons.set(data.lessons.totalCount);
        this.totalExams.set(data.exams.totalCount);

        const examItems = data.exams.items || [];
        if (examItems.length > 0) {
          const gradedSessions = examItems.filter(s => s.averageScore !== undefined && s.averageScore !== null);
          if (gradedSessions.length > 0) {
            const sum = gradedSessions.reduce((acc, curr) => acc + (curr.averageScore || 0), 0);
            this.averageScore.set(parseFloat((sum / gradedSessions.length).toFixed(2)));
          }
          this.recentExams.set(examItems.slice(0, 5));
        }

        this.recentLogs.set(data.logs.items || []);
        this.loading.set(false);
      },
      error: (err) => {
        console.error('Failed to load dashboard metrics', err);
        this.loading.set(false);
      }
    });
  }

  getScoreColorClass(score: number): string {
    if (score === 0 || score === null) return 'score-pending';
    if (score >= 4) return 'score-excellent';
    if (score >= 3) return 'score-good';
    return 'score-poor';
  }
}
