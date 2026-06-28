import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ExamService } from '../../core/services/exam.service';
import { LessonService } from '../../core/services/lesson.service';
import { StudentService } from '../../core/services/student.service';
import { AuthService } from '../../core/services/auth.service';
import { Exam } from '../../core/models/exam.models';
import { Lesson } from '../../core/models/lesson.models';
import { Student } from '../../core/models/student.models';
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
  private readonly studentService = inject(StudentService);
  readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);

  // Lists
  exams = signal<Exam[]>([]);
  lessons = signal<Lesson[]>([]);
  lessonStudents = signal<Student[]>([]);

  // Paging & Query
  totalCount = signal(0);
  totalPages = signal(0);
  currentPage = signal(1);
  pageSize = signal(10);
  sortBy = signal('examDate');
  sortDirection = signal<'asc' | 'desc'>('desc');

  // Filters
  filterLessonId = signal<number | ''>('');
  filterSearchTerm = signal<string>('');

  // Modals state
  showCreateModal = signal(false);
  isEditMode = signal(false);
  selectedExam = signal<Exam | null>(null);

  // Form Fields
  examId = signal<number | null>(null);
  selectedLessonId = signal<number | ''>('');
  selectedStudentId = signal<number | ''>('');
  examDate = signal(new Date().toISOString().substring(0, 10));
  score = signal<number | null>(null);

  // Messages
  errorMessage = signal('');
  loading = signal(false);

  ngOnInit(): void {
    this.loadExams();
    this.loadLessons();
  }

  loadExams(): void {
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

    this.examService.getExams(params).subscribe({
      next: (res) => {
        this.exams.set(res.items || []);
        this.totalCount.set(res.totalCount || 0);
        this.totalPages.set(res.totalPages || 0);
        this.loading.set(false);
      },
      error: () => {
        this.toastr.error('İmtahan qiymətlərini yükləmək mümkün olmadı.', 'Xəta');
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

  onLessonChangeInForm(): void {
    this.selectedStudentId.set('');
    this.lessonStudents.set([]);

    if (this.selectedLessonId()) {
      this.lessonService.getRegisteredStudents(Number(this.selectedLessonId())).subscribe({
        next: (res) => {
          this.lessonStudents.set(res || []);
        }
      });
    }
  }

  // Paging
  onPageChange(page: number): void {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
      this.loadExams();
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
    this.loadExams();
  }

  onSearch(): void {
    this.currentPage.set(1);
    this.loadExams();
  }

  resetFilters(): void {
    this.filterLessonId.set('');
    this.filterSearchTerm.set('');
    this.currentPage.set(1);
    this.loadExams();
  }

  // CRUD Actions
  openCreateModal(): void {
    this.isEditMode.set(false);
    this.examId.set(null);
    this.selectedLessonId.set('');
    this.selectedStudentId.set('');
    this.examDate.set(new Date().toISOString().substring(0, 10));
    this.score.set(null);
    this.lessonStudents.set([]);
    this.showCreateModal.set(true);
  }

  openEditModal(exam: Exam): void {
    this.isEditMode.set(true);
    this.examId.set(exam.id);
    this.selectedLessonId.set(exam.lessonId);
    this.selectedStudentId.set(exam.studentId);
    this.examDate.set(exam.examDate.substring(0, 10));
    this.score.set(exam.score);
    this.showCreateModal.set(true);
  }

  closeCreateModal(): void {
    this.showCreateModal.set(false);
  }

  saveExam(): void {
    if (this.isEditMode() && this.examId()) {
      const payload = {
        score: this.score() !== null ? Number(this.score()) : -1,
        examDate: this.examDate() || ''
      };
      this.examService.update(this.examId()!, payload).subscribe({
        next: () => {
          this.toastr.success('İmtahan qiyməti uğurla yeniləndi.', 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadExams();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'İmtahan qiymətini yeniləmək mümkün olmadı.', 'Xəta');
          }
        }
      });
    } else {
      const payload = {
        lessonId: this.selectedLessonId() ? Number(this.selectedLessonId()) : 0,
        studentId: this.selectedStudentId() ? Number(this.selectedStudentId()) : 0,
        examDate: this.examDate() || '',
        score: this.score() !== null ? Number(this.score()) : -1
      };
      this.examService.create(payload).subscribe({
        next: () => {
          this.toastr.success('İmtahan qiyməti uğurla qeyd edildi.', 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadExams();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'İmtahan qiymətini qeyd etmək mümkün olmadı.', 'Xəta');
          }
        }
      });
    }
  }

  deleteExam(id: number): void {
    if (confirm('Bu imtahan qeydini silmək istədiyinizə əminsiniz? Bu, qeydi proqramsal olaraq (soft delete) siləcək.')) {
      this.examService.delete(id).subscribe({
        next: () => {
          this.toastr.success('İmtahan qeydi uğurla silindi.', 'Uğurlu');
          this.loadExams();
        },
        error: (err) => {
          this.toastr.error(err.error?.message || 'İmtahan qeydini silmək mümkün olmadı.', 'Xəta');
        }
      });
    }
  }

  getScoreColorClass(score: number): string {
    if (score >= 4) return 'score-excellent';
    if (score >= 3) return 'score-good';
    return 'score-poor';
  }
}
