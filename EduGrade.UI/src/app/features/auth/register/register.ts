import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toastr = inject(ToastrService);

  username = signal('');
  email = signal('');
  password = signal('');
  firstName = signal('');
  lastName = signal('');
  role = signal('Student');
  studentNumber = signal<number | null>(null);
  
  loading = signal(false);
  success = signal(false);
  errorMessage = signal('');
  showPassword = signal(false);

  togglePasswordVisibility(): void {
    this.showPassword.update(show => !show);
  }

  onSubmit(): void {
    if (!this.username() || !this.password() || !this.firstName() || !this.lastName() || !this.role()) {
      this.toastr.warning('Zəhmət olmasa bütün tələb olunan sahələri doldurun.', 'Diqqət');
      return;
    }

    if (this.role() === 'Student') {
      if (!this.studentNumber()) {
        this.toastr.warning('Tələbələr üçün Tələbə Nömrəsi tələb olunur.', 'Diqqət');
        return;
      }
      if (this.studentNumber()! < 10000 || this.studentNumber()! > 99999) {
        this.toastr.warning('Tələbə Nömrəsi tam olaraq 5 rəqəmdən ibarət olmalıdır.', 'Diqqət');
        return;
      }
    }

    this.loading.set(true);
    this.errorMessage.set('');

    const payload = {
      username: this.username(),
      email: this.email() || null,
      password: this.password(),
      firstName: this.firstName(),
      lastName: this.lastName(),
      role: this.role(),
      studentNumber: this.role() === 'Student' ? this.studentNumber() : null
    };

    this.authService.register(payload).subscribe({
      next: () => {
        this.loading.set(false);
        this.success.set(true);
        this.toastr.success('Qeydiyyat uğurla tamamlandı!', 'Uğurlu');
      },
      error: (err) => {
        this.loading.set(false);
        this.toastr.error(err.error?.message || 'Qeydiyyat alınmadı. İstifadəçi adı və ya e-poçt artıq istifadə edilmiş ola bilər.', 'Xəta');
      }
    });
  }
}

