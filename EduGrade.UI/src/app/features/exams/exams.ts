import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ExamService } from '../../core/services/exam.service';
import { LessonService } from '../../core/services/lesson.service';
import { AuthService } from '../../core/services/auth.service';
import { ExamSession, ExamResult } from '../../core/models/exam.models';
import { Lesson } from '../../core/models/lesson.models';
import { QueryParams } from '../../core/models/common.models';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-exams',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './exams.html',
  styleUrl: './exams.css'
})
export class Exams implements OnInit {
  private readonly examService = inject(ExamService);
  private readonly lessonService = inject(LessonService);
  readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);

  // View States
  viewMode = signal<'sessions' | 'results'>('sessions');

  // Session List State
  sessions = signal<ExamSession[]>([]);
  lessons = signal<Lesson[]>([]);
  totalCount = signal(0);
  totalPages = signal(0);
  currentPage = signal(1);
  pageSize = signal(10);
  sortBy = signal('examDate');
  sortDirection = signal<'asc' | 'desc'>('desc');

  // Filters
  filterLessonId = signal<number | ''>('');
  filterSearchTerm = signal<string>('');

  // Create Session Modal State
  showCreateSessionModal = signal(false);
  selectedLessonId = signal<number | ''>('');
  examDate = signal(new Date().toISOString().substring(0, 10));
  sessionTitle = signal<string>('');

  // Results View State
  selectedSession = signal<ExamSession | null>(null);
  sessionResults = signal<ExamResult[]>([]);

  // Messages
  loading = signal(false);
  resultsLoading = signal(false);

  ngOnInit(): void {
    this.loadSessions();
    this.loadLessons();
  }

  loadSessions(): void {
    this.loading.set(true);
    const params: QueryParams = {
      pageNumber: this.currentPage(),
      pageSize: this.pageSize(),
      sortBy: this.sortBy(),
      sortDirection: this.sortDirection()
    };

    if (this.filterLessonId() !== '') {
      params['lessonId'] = this.filterLessonId();
    }
    if (this.filterSearchTerm() !== '') {
      params['searchTerm'] = this.filterSearchTerm();
    }

    this.examService.getSessions(params).subscribe({
      next: (res) => {
        this.sessions.set(res.items || []);
        this.totalCount.set(res.totalCount || 0);
        this.totalPages.set(res.totalPages || 0);
        this.loading.set(false);
      },
      error: () => {
        this.toastr.error('İmtahan sessiyalarını yükləmək mümkün olmadı.', 'Xəta');
        this.loading.set(false);
      }
    });
  }

  loadLessons(): void {
    this.lessonService.getLessons({ pageNumber: 1, pageSize: 200 }).subscribe({
      next: (res) => {
        this.lessons.set(res.items || []);
      }
    });
  }

  // Paging
  onPageChange(page: number): void {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
      this.loadSessions();
    }
  }

  onSort(field: string): void {
    if (this.sortBy() === field) {
      this.sortDirection.set(this.sortDirection() === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortBy.set(field);
      this.sortDirection.set('asc');
    }
    this.currentPage.set(1);
    this.loadSessions();
  }

  onSearch(): void {
    this.currentPage.set(1);
    this.loadSessions();
  }

  resetFilters(): void {
    this.filterLessonId.set('');
    this.filterSearchTerm.set('');
    this.currentPage.set(1);
    this.loadSessions();
  }

  // Session CRUD
  openCreateSessionModal(): void {
    this.selectedLessonId.set('');
    this.examDate.set(new Date().toISOString().substring(0, 10));
    this.sessionTitle.set('');
    this.showCreateSessionModal.set(true);
  }

  closeCreateSessionModal(): void {
    this.showCreateSessionModal.set(false);
  }

  saveSession(): void {
    const payload = {
      lessonId: this.selectedLessonId() ? Number(this.selectedLessonId()) : 0,
      examDate: this.examDate() || '',
      title: this.sessionTitle()
    };

    this.examService.createSession(payload).subscribe({
      next: (res) => {
        this.toastr.success(res.message, 'Uğurlu');
        this.showCreateSessionModal.set(false);
        this.loadSessions();
      },
      error: (err) => {
        if (err.status === 400 && err.error?.errors) {
          const validationErrors = Object.values(err.error.errors).flat();
          if (validationErrors.length > 0) {
            this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
          }
        } else {
          this.toastr.error(err.error?.message || 'İmtahan sessiyasını yaratmaq mümkün olmadı.', 'Xəta');
        }
      }
    });
  }

  deleteSession(id: number): void {
    if (confirm('Bu imtahan sessiyasını silmək istədiyinizə əminsiniz? Bütün tələbə nəticələri də silinəcək.')) {
      this.examService.deleteSession(id).subscribe({
        next: (res) => {
          this.toastr.success(res.message, 'Uğurlu');
          this.loadSessions();
        },
        error: (err) => {
          this.toastr.error(err.error?.message || 'İmtahan sessiyasını silmək mümkün olmadı.', 'Xəta');
        }
      });
    }
  }

  // Results Management
  viewSessionResults(session: ExamSession): void {
    this.selectedSession.set(session);
    this.viewMode.set('results');
    this.loadResults(session.id);
  }

  backToSessions(): void {
    this.viewMode.set('sessions');
    this.selectedSession.set(null);
    this.sessionResults.set([]);
    this.loadSessions(); // refresh counts
  }

  loadResults(sessionId: number): void {
    this.resultsLoading.set(true);
    this.examService.getResultsBySession(sessionId).subscribe({
      next: (res) => {
        this.sessionResults.set(res || []);
        this.resultsLoading.set(false);
      },
      error: () => {
        this.toastr.error('Nəticələri yükləmək mümkün olmadı.', 'Xəta');
        this.resultsLoading.set(false);
      }
    });
  }

  updateResultScore(result: ExamResult, newScore: number | null): void {
    this.examService.updateResultScore(result.examSessionId, result.id, newScore).subscribe({
      next: (res) => {
        this.toastr.success(res.message, 'Uğurlu');
        result.score = newScore !== null ? Number(newScore) : undefined;
        this.sessionResults.update(results => [...results]);
        this.recalculateAverageScore();
      },
      error: (err) => {
        if (err.status === 400 && err.error?.errors) {
          const validationErrors = Object.values(err.error.errors).flat();
          if (validationErrors.length > 0) {
            this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
          }
        } else {
          this.toastr.error(err.error?.message || 'Qiyməti yeniləmək mümkün olmadı.', 'Xəta');
        }
      }
    });
  }

  recalculateAverageScore(): void {
    const session = this.selectedSession();
    if (!session) return;
    
    const results = this.sessionResults();
    let sum = 0;
    let count = 0;
    
    for (const result of results) {
      if (result.score !== null && result.score !== undefined) {
        sum += result.score;
        count++;
      }
    }
    
    const avg = count > 0 ? sum / count : 0;
    
    this.selectedSession.update(s => {
      if (s) {
        return { ...s, averageScore: avg };
      }
      return s;
    });
  }

  getScoreColorClass(score?: number | null): string {
    if (score === undefined || score === null) return 'score-pending';
    if (score >= 4) return 'score-excellent';
    if (score >= 3) return 'score-good';
    return 'score-poor';
  }
}
