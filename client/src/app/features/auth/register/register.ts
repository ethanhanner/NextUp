import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '@core/auth/auth-service';
import { RegisterRequest } from '@core/auth/requests';
import { ValidationProblemDetails } from '@core/models/validation-problem-details';
import { TextInput } from '@shared/components/text-input/text-input';

@Component({
  imports: [ReactiveFormsModule, TextInput, RouterLink],
  selector: 'app-register',
  styleUrl: './register.scss',
  templateUrl: './register.html',
})
export class Register {
  private authService = inject(AuthService);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  protected registerReq = {} as RegisterRequest;
  protected registerForm: FormGroup;
  errorMessage = signal<string | null>(null);

  constructor() {
    this.registerForm = this.fb.group({
      userName: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(15)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(20)]],
      confirmPassword: ['', [Validators.required, this.matchValues('password')]]
    });
    
    this.registerForm.controls['password'].valueChanges.subscribe(() => {
      this.registerForm.controls['confirmPassword'].updateValueAndValidity();
    })
  }

  register() {
    this.errorMessage.set(null);

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      const count = this.getInvalidFieldCount();
      this.errorMessage.set(
        `Please fix the ${count} highlighted ${count === 1 ? 'field' : 'fields'} below before creating your account.`
      );
      return;
    }

    // form is valid
    const formData = { ...this.registerForm.value };
    this.authService.register(formData).subscribe({
      next: () => {
        this.router.navigateByUrl('/');
      },
      error: (error: HttpErrorResponse) => {
        if (error.status === 400) {
          const problem = error.error as ValidationProblemDetails;

          if (problem?.errors) {
            const messages = Object.values(problem.errors).flat();
            this.errorMessage.set(messages.join(' '));
            return;
          }
        }
        this.errorMessage.set('An unexpected error occurred. Please try again.');
      }
    });
  }

  matchValues(matchTo: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const parent = control.parent;
      if (!parent) return null;

      const matchValue = parent.get(matchTo)?.value;
      return control.value === matchValue ? null : { passwordMismatch: true };
    }
  }

  getInvalidFieldCount(): number {
    return Object.values(this.registerForm.controls)
      .filter(control => control.invalid)
      .length;
  }
}
