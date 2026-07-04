import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LessonService } from '../../core/services/lesson.service';
import { StudentService } from '../../core/services/student.service';
import { TeacherService } from '../../core/services/teacher.service';
import { AuthService } from '../../core/services/auth.service';
import { Lesson } from '../../core/models/lesson.models';
import { Student } from '../../core/models/student.models';
import { Teacher } from '../../core/models/teacher.models';
import { QueryParams } from '../../core/models/common.models';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-lessons',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './lessons.html',
  styleUrl: './lessons.css'
})
export class Lessons implements OnInit {
  private readonly lessonService = inject(LessonService);
  private readonly studentService = inject(StudentService);
  private readonly teacherService = inject(TeacherService);
  readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);

  // Lists
  lessons = signal<Lesson[]>([]);
  allStudents = signal<Student[]>([]);
  allTeachers = signal<Teacher[]>([]);
  registeredStudents = signal<Student[]>([]);

  // Paging & Query
  totalCount = signal(0);
  totalPages = signal(0);
  currentPage = signal(1);
  pageSize = signal(10);
  sortBy = signal('name');
  sortDirection = signal<'asc' | 'desc'>('asc');

  // Filters
  searchText = signal('');
  filterGrade = signal<number | ''>('');

  // Modals state
  showCreateModal = signal(false);
  showEnrollModal = signal(false);
  isEditMode = signal(false);
  selectedLesson = signal<Lesson | null>(null);
  selectedStudentToEnrollId = signal<number | ''>('');

  // Form Fields
  lessonId = signal<number | null>(null);
  lessonCode = signal('');
  lessonName = signal('');
  lessonGrade = signal<number | null>(null);
  selectedTeacherId = signal<number | ''>('');

  // Messages
  errorMessage = signal('');
  enrollMessage = signal('');
  loading = signal(false);

  ngOnInit(): void {
    this.loadLessons();
    if (this.authService.hasPermission('Lesson.Update') || this.authService.hasPermission('Lesson.Create')) {
      this.loadAllStudents();
      this.loadAllTeachers();
    }
  }

  loadAllTeachers(): void {
    this.teacherService.getTeachers({ pageNumber: 1, pageSize: 200 }).subscribe({
      next: (res) => {
        this.allTeachers.set(res.items || []);
      }
    });
  }

  loadLessons(): void {
    this.loading.set(true);
    const params: QueryParams = {
      pageNumber: this.currentPage(),
      pageSize: this.pageSize(),
      sortBy: this.sortBy(),
      sortDirection: this.sortDirection()
    };

    if (this.searchText()) {
      params['searchText'] = this.searchText();
    }
    if (this.filterGrade() !== '') {
      params['grade'] = this.filterGrade();
    }

    this.lessonService.getLessons(params).subscribe({
      next: (res) => {
        this.lessons.set(res.items || []);
        this.totalCount.set(res.totalCount || 0);
        this.totalPages.set(res.totalPages || 0);
        this.loading.set(false);
      },
      error: (err) => {
        this.toastr.error('Dərsləri yükləmək mümkün olmadı.', 'Xəta');
        this.loading.set(false);
      }
    });
  }

  loadAllStudents(): void {
    this.studentService.getStudents({ pageNumber: 1, pageSize: 200 }).subscribe({
      next: (res) => {
        this.allStudents.set(res.items || []);
      }
    });
  }

  // Paging
  onPageChange(page: number): void {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
      this.loadLessons();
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
    this.loadLessons();
  }

  onSearch(): void {
    this.currentPage.set(1);
    this.loadLessons();
  }

  resetFilters(): void {
    this.searchText.set('');
    this.filterGrade.set('');
    this.currentPage.set(1);
    this.loadLessons();
  }

  // CRUD Actions
  openCreateModal(): void {
    this.isEditMode.set(false);
    this.lessonId.set(null);
    this.lessonCode.set('');
    this.lessonName.set('');
    this.lessonGrade.set(null);
    this.selectedTeacherId.set('');
    this.showCreateModal.set(true);
  }

  openEditModal(lesson: Lesson): void {
    this.isEditMode.set(true);
    this.lessonId.set(lesson.id);
    this.lessonCode.set(lesson.code);
    this.lessonName.set(lesson.name);
    this.lessonGrade.set(lesson.grade);
    this.selectedTeacherId.set(lesson.teacherId || '');
    this.showCreateModal.set(true);
  }

  closeCreateModal(): void {
    this.showCreateModal.set(false);
  }

  saveLesson(): void {
    const selectedTeacher = this.allTeachers().find(t => t.id === Number(this.selectedTeacherId()));

    const payload = {
      code: this.lessonCode() || '',
      name: this.lessonName() || '',
      grade: this.lessonGrade() ? Number(this.lessonGrade()) : 0,
      teacherId: selectedTeacher?.id || 0,
      teacherFirstName: selectedTeacher?.firstName || '',
      teacherLastName: selectedTeacher?.lastName || ''
    };

    if (this.isEditMode() && this.lessonId()) {
      this.lessonService.update(this.lessonId()!, payload).subscribe({
        next: (res) => {
          this.toastr.success(res.message, 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadLessons();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'Dərsi yeniləmək mümkün olmadı.', 'Xəta');
          }
        }
      });
    } else {
      this.lessonService.create(payload).subscribe({
        next: (res) => {
          this.toastr.success(res.message, 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadLessons();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'Dərs yaratmaq mümkün olmadı.', 'Xəta');
          }
        }
      });
    }
  }

  deleteLesson(id: number): void {
    if (confirm('Bu dərsi silmək istədiyinizə əminsiniz? Bu, qeydi proqramsal olaraq (soft delete) siləcək.')) {
      this.lessonService.delete(id).subscribe({
        next: (res) => {
          this.toastr.success(res.message, 'Uğurlu');
          this.loadLessons();
        },
        error: (err) => {
          this.toastr.error(err.error?.message || 'Dərsi silmək mümkün olmadı.', 'Xəta');
        }
      });
    }
  }

  // Enrolling / Student Registration Actions
  openEnrollModal(lesson: Lesson): void {
    this.selectedLesson.set(lesson);
    this.selectedStudentToEnrollId.set('');
    this.loadRegisteredStudents(lesson.id);
    this.showEnrollModal.set(true);
  }

  closeEnrollModal(): void {
    this.showEnrollModal.set(false);
    this.selectedLesson.set(null);
  }

  loadRegisteredStudents(lessonId: number): void {
    this.lessonService.getRegisteredStudents(lessonId).subscribe({
      next: (res) => {
        this.registeredStudents.set(res || []);
      }
    });
  }

  enrollStudent(): void {
    if (!this.selectedLesson() || !this.selectedStudentToEnrollId()) {
      this.toastr.warning('Zəhmət olmasa bir tələbə seçin.', 'Diqqət');
      return;
    }

    const studentId = Number(this.selectedStudentToEnrollId());

    this.lessonService.registerStudent(this.selectedLesson()!.id, studentId).subscribe({
      next: (res) => {
        this.selectedStudentToEnrollId.set('');
        this.toastr.success(res.message || 'Tələbə uğurla qeydiyyatdan keçirildi!', 'Uğurlu');
        this.loadRegisteredStudents(this.selectedLesson()!.id);
      },
      error: (err) => {
        this.toastr.error(err.error?.message || 'Tələbəni qeydiyyatdan keçirmək mümkün olmadı.', 'Xəta');
      }
    });
  }

  unenrollStudent(studentId: number): void {
    if (!this.selectedLesson()) return;

    if (confirm('Bu tələbənin dərsdən qeydiyyatını silmək istədiyinizə əminsiniz?')) {
      this.lessonService.unregisterStudent(this.selectedLesson()!.id, studentId).subscribe({
        next: (res) => {
          this.toastr.success(res.message || 'Tələbənin qeydiyyatı uğurla silindi.', 'Uğurlu');
          this.loadRegisteredStudents(this.selectedLesson()!.id);
        },
        error: (err) => {
          this.toastr.error(err.error?.message || 'Tələbənin qeydiyyatını silmək mümkün olmadı.', 'Xəta');
        }
      });
    }
  }

  // Helper to filter dropdown for student choices to only those not enrolled
  getAvailableStudents(): Student[] {
    const regIds = new Set(this.registeredStudents().map(s => s.id));
    return this.allStudents().filter(student => !regIds.has(student.id));
  }
}
