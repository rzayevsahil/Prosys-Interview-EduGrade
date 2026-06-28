import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TeacherService } from '../../core/services/teacher.service';
import { AuthService } from '../../core/services/auth.service';
import { Teacher } from '../../core/models/teacher.models';
import { Lesson } from '../../core/models/lesson.models';
import { QueryParams } from '../../core/models/common.models';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-teachers',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './teachers.html',
  styleUrl: './teachers.css'
})
export class Teachers implements OnInit {
  private readonly teacherService = inject(TeacherService);
  readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);

  // Lists
  teachers = signal<Teacher[]>([]);
  selectedTeacherLessons = signal<Lesson[]>([]);

  // Paging & Query
  totalCount = signal(0);
  totalPages = signal(0);
  currentPage = signal(1);
  pageSize = signal(10);
  sortBy = signal('firstName');
  sortDirection = signal<'asc' | 'desc'>('asc');

  // Filters
  searchText = signal('');

  // Modals
  showCreateModal = signal(false);
  showDetailsModal = signal(false);
  isEditMode = signal(false);
  selectedTeacher = signal<Teacher | null>(null);

  // Form fields
  teacherId = signal<number | null>(null);
  formFirstName = signal('');
  formLastName = signal('');
  formEmail = signal('');

  // State
  errorMessage = signal('');
  loading = signal(false);
  detailsLoading = signal(false);

  ngOnInit(): void {
    this.loadTeachers();
  }

  loadTeachers(): void {
    this.loading.set(true);
    const params: QueryParams = {
      pageNumber: this.currentPage(),
      pageSize: this.pageSize(),
      sortBy: this.sortBy(),
      sortDirection: this.sortDirection()
    };
    if (this.searchText()) params['searchText'] = this.searchText();

    this.teacherService.getTeachers(params).subscribe({
      next: (res) => {
        this.teachers.set(res.items || []);
        this.totalCount.set(res.totalCount || 0);
        this.totalPages.set(res.totalPages || 0);
        this.loading.set(false);
      },
      error: () => {
        this.toastr.error('Müəllimləri yükləmək mümkün olmadı.', 'Xəta');
        this.loading.set(false);
      }
    });
  }

  onPageChange(page: number): void {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
      this.loadTeachers();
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
    this.loadTeachers();
  }

  onSearch(): void {
    this.currentPage.set(1);
    this.loadTeachers();
  }

  resetFilters(): void {
    this.searchText.set('');
    this.currentPage.set(1);
    this.loadTeachers();
  }

  // CRUD Actions
  openCreateModal(): void {
    this.isEditMode.set(false);
    this.teacherId.set(null);
    this.formFirstName.set('');
    this.formLastName.set('');
    this.formEmail.set('');
    this.showCreateModal.set(true);
  }

  openEditModal(teacher: Teacher): void {
    this.isEditMode.set(true);
    this.teacherId.set(teacher.id);
    this.formFirstName.set(teacher.firstName);
    this.formLastName.set(teacher.lastName);
    this.formEmail.set(teacher.email);
    this.showCreateModal.set(true);
  }

  closeCreateModal(): void {
    this.showCreateModal.set(false);
  }

  saveTeacher(): void {
    const payload = {
      firstName: this.formFirstName() || '',
      lastName: this.formLastName() || '',
      email: this.formEmail() || ''
    };

    if (this.isEditMode() && this.teacherId()) {
      this.teacherService.update(this.teacherId()!, payload).subscribe({
        next: () => {
          this.toastr.success('Müəllim uğurla yeniləndi.', 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadTeachers();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'Müəllimi yeniləmək mümkün olmadı.', 'Xəta');
          }
        }
      });
    } else {
      this.teacherService.create(payload).subscribe({
        next: () => {
          this.toastr.success('Müəllim uğurla yaradıldı.', 'Uğurlu');
          this.showCreateModal.set(false);
          this.loadTeachers();
        },
        error: (err) => {
          if (err.status === 400 && err.error?.errors) {
            const validationErrors = Object.values(err.error.errors).flat();
            if (validationErrors.length > 0) {
              this.toastr.error(validationErrors[0] as string, 'Doğrulama Xətası');
            }
          } else {
            this.toastr.error(err.error?.message || 'Müəllim yaratmaq mümkün olmadı.', 'Xəta');
          }
        }
      });
    }
  }

  deleteTeacher(id: number): void {
    if (confirm('Bu müəllimi silmək istədiyinizə əminsiniz? Bu, qeydi proqramsal olaraq (soft delete) siləcək.')) {
      this.teacherService.delete(id).subscribe({
        next: () => {
          this.toastr.success('Müəllim uğurla silindi.', 'Uğurlu');
          this.loadTeachers();
        },
        error: (err) => this.toastr.error(err.error?.message || 'Müəllimi silmək mümkün olmadı.', 'Xəta')
      });
    }
  }

  // Details Modal
  openDetailsModal(teacher: Teacher): void {
    this.selectedTeacher.set(teacher);
    this.selectedTeacherLessons.set([]);
    this.detailsLoading.set(true);
    this.showDetailsModal.set(true);

    this.teacherService.getTeacherLessons(teacher.id).subscribe({
      next: (lessons) => {
        this.selectedTeacherLessons.set(lessons || []);
        this.detailsLoading.set(false);
      },
      error: () => {
        this.detailsLoading.set(false);
      }
    });
  }

  closeDetailsModal(): void {
    this.showDetailsModal.set(false);
    this.selectedTeacher.set(null);
  }

  hasAccount(teacher: Teacher): boolean {
    return !!teacher.applicationUserId;
  }
}
