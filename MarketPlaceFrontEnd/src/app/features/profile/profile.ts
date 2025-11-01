import { Component, ChangeDetectionStrategy, signal, inject, OnInit, ChangeDetectorRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { UserService } from '../../core/services/user.service';
import { AuthService } from '../../core/services/auth.service';
import { User, UpdateUserRequest } from '../../core/models/user.model';
import { NavbarComponent } from '../../shared/components/navbar/navbar';

@Component({
  selector: 'app-profile',
  imports: [CommonModule, ReactiveFormsModule, RouterModule, NavbarComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './profile.html',
  styleUrl: './profile.css'
})
export class ProfileComponent implements OnInit {
  private userService: UserService = inject(UserService);
  private authService: AuthService = inject(AuthService);
  private router: Router = inject(Router);
  private fb: FormBuilder = inject(FormBuilder);
  private cdr: ChangeDetectorRef = inject(ChangeDetectorRef);
  
  profileForm: FormGroup;
  user = signal<User | null>(null);
  loading = signal<boolean>(false);
  saving = signal<boolean>(false);
  error = signal<string | null>(null);
  success = signal<boolean>(false);

  constructor() {
    this.profileForm = this.fb.group({
      email: [{ value: '', disabled: true }],
      username: ['', [Validators.required, Validators.minLength(3), Validators.pattern('^[a-zA-Z0-9_]+$')]],
      firstName: ['', [Validators.required, Validators.minLength(2)]],
      lastName: ['', [Validators.required, Validators.minLength(2)]],
      phoneNumber: [''],
      profileImageUrl: ['']
    });
  }

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.loading.set(true);
    this.error.set(null);

    this.userService.getProfile().subscribe({
      next: (user: User) => {
        this.user.set(user);
        this.profileForm.patchValue({
          email: user.email,
          username: user.username,
          firstName: user.firstName,
          lastName: user.lastName,
          phoneNumber: user.phoneNumber || '',
          profileImageUrl: user.profileImageUrl || ''
        });
        this.loading.set(false);
        this.cdr.markForCheck();
      },
      error: (err: any) => {
        this.error.set(err.error?.message || 'Error al cargar el perfil');
        this.loading.set(false);
        this.cdr.markForCheck();
      }
    });
  }

  onSubmit(): void {
    if (this.profileForm.invalid || this.saving()) {
      return;
    }

    this.saving.set(true);
    this.error.set(null);
    this.success.set(false);

    const request: UpdateUserRequest = {
      username: this.profileForm.value.username,
      firstName: this.profileForm.value.firstName,
      lastName: this.profileForm.value.lastName,
      phoneNumber: this.profileForm.value.phoneNumber || null,
      profileImageUrl: this.profileForm.value.profileImageUrl || null
    };

    this.userService.updateProfile(request).subscribe({
      next: (updatedUser: User) => {
        // Update auth service with new user data
        const currentToken = this.authService.getToken();
        if (currentToken) {
          localStorage.setItem('current_user', JSON.stringify(updatedUser));
          // Update the signal in auth service
          (this.authService as any).currentUserSignal.set(updatedUser);
        }

        this.user.set(updatedUser);
        this.saving.set(false);
        this.success.set(true);
        this.cdr.markForCheck();

        // Hide success message after 3 seconds
        setTimeout(() => {
          this.success.set(false);
          this.cdr.markForCheck();
        }, 3000);
      },
      error: (err: any) => {
        this.error.set(err.error?.message || 'Error al actualizar el perfil');
        this.saving.set(false);
        this.cdr.markForCheck();
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
}

