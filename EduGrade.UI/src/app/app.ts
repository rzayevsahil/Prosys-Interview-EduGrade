import { Component, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterLink, RouterLinkActive, Router } from '@angular/router';
import { AuthService } from './core/services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/auth/login']);
  }

  getRoleBadgeClass(role: string | undefined): string {
    if (!role) return '';
    switch (role.toLowerCase()) {
      case 'admin':
        return 'badge-admin';
      case 'teacher':
        return 'badge-teacher';
      case 'student':
        return 'badge-student';
      default:
        return '';
    }
  }

  getPageTitle(): string {
    const url = this.router.url;
    if (url.startsWith('/dashboard')) return 'İdarə Paneli';
    if (url.startsWith('/profile')) return 'Profil Məlumatları';
    if (url.startsWith('/lessons')) return 'Dərslərin İdarə Edilməsi';
    if (url.startsWith('/students')) return 'Tələbə Bazası';
    if (url.startsWith('/teachers')) return 'Müəllimlər Kataloqu';
    if (url.startsWith('/exams')) return 'İmtahanlar və Qiymətlər';
    if (url.startsWith('/logs')) return 'Sistem Fəaliyyət Jurnalı';
    return 'EduGrade';
  }
}
