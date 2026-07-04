import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.html',
  styleUrl: './profile.css'
})
export class Profile implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly toastr = inject(ToastrService);

  firstName = signal('');
  lastName = signal('');
  username = signal('');
  email = signal('');
  role = signal('');
  studentNumber = signal<number | undefined>(undefined);

  currentPassword = signal('');
  newPassword = signal('');
  confirmPassword = signal('');

  loading = signal(false);
  saving = signal(false);

  // For show/hide password fields
  showCurrentPassword = signal(false);
  showNewPassword = signal(false);
  showConfirmPassword = signal(false);

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.loading.set(true);
    this.authService.getProfile().subscribe({
      next: (profile) => {
        this.firstName.set(profile.firstName || '');
        this.lastName.set(profile.lastName || '');
        this.username.set(profile.username || '');
        this.email.set(profile.email || '');
        this.role.set(profile.role || '');
        this.studentNumber.set(profile.studentNumber);
        this.loading.set(false);
      },
      error: (err) => {
        this.toastr.error('Profil məlumatlarını yükləmək mümkün olmadı.', 'Xəta');
        this.loading.set(false);
      }
    });
  }

  toggleCurrentPassword(): void {
    this.showCurrentPassword.update(v => !v);
  }

  toggleNewPassword(): void {
    this.showNewPassword.update(v => !v);
  }

  toggleConfirmPassword(): void {
    this.showConfirmPassword.update(v => !v);
  }

  onSubmit(): void {
    if (!this.firstName() || !this.lastName()) {
      this.toastr.warning('Zəhmət olmasa bütün tələb olunan sahələri doldurun.', 'Diqqət');
      return;
    }

    if (this.newPassword()) {
      if (!this.currentPassword()) {
        this.toastr.warning('Şifrəni dəyişmək üçün cari şifrənizi daxil etməlisiniz.', 'Diqqət');
        return;
      }
      if (this.newPassword() !== this.confirmPassword()) {
        this.toastr.warning('Yeni şifrə və təsdiq şifrəsi uyğun gəlmir.', 'Diqqət');
        return;
      }
      if (this.newPassword().length < 6) {
        this.toastr.warning('Yeni şifrə ən azı 6 simvoldan ibarət olmalıdır.', 'Diqqət');
        return;
      }
    }

    this.saving.set(true);

    const payload = {
      firstName: this.firstName(),
      lastName: this.lastName(),
      email: this.email() || '',
      currentPassword: this.currentPassword() || null,
      newPassword: this.newPassword() || null
    };

    this.authService.updateProfile(payload).subscribe({
      next: () => {
        this.saving.set(false);
        this.toastr.success('Profil məlumatlarınız uğurla yeniləndi.', 'Uğurlu');
        
        // Reset password fields
        this.currentPassword.set('');
        this.newPassword.set('');
        this.confirmPassword.set('');
        
        // Reload details
        this.loadProfile();
      },
      error: (err) => {
        this.saving.set(false);
        this.toastr.error(err.error?.message || 'Profil məlumatlarını yeniləmək mümkün olmadı. Cari şifrənizin doğruluğunu yoxlayın.', 'Xəta');
      }
    });
  }
}

