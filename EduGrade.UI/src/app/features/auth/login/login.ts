import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly toastr = inject(ToastrService);

  username = signal('');
  password = signal('');
  loading = signal(false);
  errorMessage = signal('');
  showPassword = signal(false);

  togglePasswordVisibility(): void {
    this.showPassword.update(show => !show);
  }

  onSubmit(): void {
    if (!this.username() || !this.password()) {
      this.toastr.warning('Zəhmət olmasa bütün sahələri doldurun.', 'Diqqət');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.authService.login({ username: this.username(), password: this.password() }).subscribe({
      next: () => {
        this.loading.set(false);
        this.toastr.success('Uğurla daxil oldunuz.', 'Uğurlu');
        this.router.navigate(['/dashboard']);
      },
      error: (err) => {
        this.loading.set(false);
        this.toastr.error(err.error?.message || 'Daxil olmaq alınmadı. Zəhmət olmasa məlumatlarınızı yoxlayın.', 'Xəta');
      }
    });
  }
}
