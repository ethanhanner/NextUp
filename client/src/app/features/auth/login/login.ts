import { Component, inject, signal } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { TextInput } from '@shared/components/text-input/text-input';
import { LoginRequest } from '@core/auth/requests';
import { AuthService } from '@core/auth/auth-service';

@Component({
  imports: [ReactiveFormsModule, TextInput, RouterLink],
  selector: 'app-login',
  styleUrl: './login.scss',
  templateUrl: './login.html',
})
export class Login {
  private authService = inject(AuthService);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  protected loginReq = {} as LoginRequest;
  protected loginForm: FormGroup;
  errorMessage = signal<string | null>(null);

  constructor() {
    this.loginForm = this.fb.group({
      userName: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  login() {
    this.errorMessage.set(null);
    
    if (this.loginForm.valid) {
      const formData = { ...this.loginForm.value };
      this.authService.login(formData).subscribe({
        next: () => {
          this.router.navigateByUrl('/');
        },
        error: error => {
          this.errorMessage.set(error.error ?? 'An unexpected error occurred.');
        }
      });
    }
  }
}
