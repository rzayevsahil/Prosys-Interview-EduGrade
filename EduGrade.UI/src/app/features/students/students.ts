import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StudentService } from '../../core/services/student.service';
import { AuthService } from '../../core/services/auth.service';
import { Student } from '../../core/models/student.models';
import { Lesson } from '../../core/models/lesson.models';
import { ExamResult } from '../../core/models/exam.models';
import { QueryParams } from '../../core/models/common.models';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {
  private readonly studentService = inject(StudentService);
  readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);

  // Signals for state
  students = signal<Student[]>([]);
  selectedStudentLessons = signal<Lesson[]>([]);
  selectedStudentExams = signal<ExamResult[]>([]);

  // Paging & Query
  totalCount = signal(0);
  totalPages = signal(0);
  currentPage = signal(1);
  pageSize = signal(10);
  sortBy = signal('firstName');
  sortDirection = signal<'asc' | 'desc'>('asc');

  // Filters
  searchText = signal('');
  filterGrade = signal<number | ''>('');

  // Modals state
  showCreateModal = signal(false);
  showDetailsModal = signal(false);
  isEditMode = signal(false);
  selectedStudent = signal<Student | null>(null);

  // Form Fields
  studentId = signal<number | null>(null);
  studentNumber = signal<number | null>(null);
  firstName = signal('');
  lastName = signal('');
  studentGrade = signal<number | null>(null);

  // Messages
  errorMessage = signal('');
  loading = signal(false);
  detailsLoading = signal(false);

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.loading.set(true);
    const params: QueryParams = {
      pageNumber: this.currentPage(),
      pageSize: this.pageSize(),
      sortBy: this.sortBy(),
      sortDirection: this.sortDirection()
    };

    const search = this.searchText();
    if (search) {
      if (!isNaN(Number(search)) && search.trim().length > 0) {
        params['number'] = Number(search);
      } else {
        params['searchText'] = search;
      }
    }
    const grade = this.filterGrade();
    if (grade !== '') {
      params['grade'] = grade;
    }

    this.studentService.getStudents(params).subscribe({
      next: (res) => {
        this.students.set(res.items || []);
        this.totalCount.set(res.totalCount || 0);
        this.totalPages.set(res.totalPages || 0);
        this.loading.set(false);
      },
      error: () => {
        this.toastr.error('Tələbələri yükləmək mümkün olmadı.', 'Xəta');
        this.loading.set(false);
      }
    });
  }

  // Paging
  onPageChange(page: number): void {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
      this.loadStudents();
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
    this.loadStudents();
  }

  onSearch(): void {
    this.currentPage.set(1);
    this.loadStudents();
  }

  resetFilters(): void {
    this.searchText.set('');
    this.filterGrade.set('');
    this.currentPage.set(1);
    this.loadStudents();
  }

  // CRUD Actions
  openCreateModal(): void {
    this.isEditMode.set(false);
    this.studentId.set(null);
    this.studentNumber.set(null);
    this.firstName.set('');
    this.lastName.set('');
    this.studentGrade.set(null);
    this.showCreateModal.set(true);
  }

  openEditModal(student: Student): void {
    this.isEditMode.set(true);
    this.studentId.set(student.id);
    this.studentNumber.set(student.number);
    this.firstName.set(student.firstName);
    this.lastName.set(student.lastName);
    this.studentGrade.set(student.grade);
    this.showCreateModal.set(true);
  }

  closeCreateModal(): void {
    this.showCreateModal.set(false);
  }

  saveStudent(): void {
    const payload = {
      number: this.studentNumber() ? Number(this.studentNumber()) : 0,
      firstName: this.firstName() || '',
      lastName: this.lastName() || '',
      grade: this.studentGrade() ? Number(this.studentGrade()) : 0
    };

    if (this.isEditMode() && this.studentId()) {
      this.studentService.update(this.studentId()!, payload).subscribe({
        next: () => {
          this.toastr.success('Tələbə uğurla yeniləndi.', 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadStudents();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'Tələbəni yeniləmək mümkün olmadı.', 'Xəta');
          }
        }
      });
    } else {
      this.studentService.create(payload).subscribe({
        next: () => {
          this.toastr.success('Tələbə uğurla yaradıldı.', 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadStudents();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'Tələbə yaratmaq mümkün olmadı.', 'Xəta');
          }
        }
      });
    }
  }

  deleteStudent(id: number): void {
    if (confirm('Bu tələbəni silmək istədiyinizə əminsiniz? Bu, qeydi proqramsal olaraq (soft delete) siləcək.')) {
      this.studentService.delete(id).subscribe({
        next: () => {
          this.toastr.success('Tələbə uğurla silindi.', 'Uğurlu');
          this.loadStudents();
        },
        error: (err) => {
          this.toastr.error(err.error?.message || 'Tələbəni silmək mümkün olmadı.', 'Xəta');
        }
      });
    }
  }

  // Details Modal Actions
  openDetailsModal(student: Student): void {
    this.selectedStudent.set(student);
    this.selectedStudentLessons.set([]);
    this.selectedStudentExams.set([]);
    this.detailsLoading.set(true);
    this.showDetailsModal.set(true);

    this.studentService.getStudentLessons(student.id).subscribe({
      next: (lessons) => {
        this.selectedStudentLessons.set(lessons);
      }
    });

    this.studentService.getStudentExams(student.id).subscribe({
      next: (exams) => {
        this.selectedStudentExams.set(exams);
        this.detailsLoading.set(false);
      },
      error: () => {
        this.detailsLoading.set(false);
      }
    });
  }

  closeDetailsModal(): void {
    this.showDetailsModal.set(false);
    this.selectedStudent.set(null);
  }

  getScoreColorClass(score?: number | null): string {
    if (score === undefined || score === null) return 'score-pending';
    if (score >= 4) return 'score-excellent';
    if (score >= 3) return 'score-good';
    return 'score-poor';
  }
}


