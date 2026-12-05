import { Component, inject } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ReactiveFormsModule, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { AccountService } from '../account-service';
import { RegisterRequest } from '../account-models';
import { TextInput } from '../../../shared/components/text-input/text-input';
import { Router, RouterLink } from '@angular/router';

@Component({
  imports: [ReactiveFormsModule, TextInput, RouterLink],
  selector: 'app-register',
  styleUrl: './register.css',
  templateUrl: './register.html',
})
export class Register {
  protected accountService = inject(AccountService);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  protected registerReq = {} as RegisterRequest;
  protected registerForm: FormGroup;

  constructor() {
    this.registerForm = this.fb.group({
      userName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(16)]],
      confirmPassword: ['', [Validators.required, this.matchValues('password')]]
    });

    this.registerForm.controls['password'].valueChanges.subscribe(() => {
      this.registerForm.controls['confirmPassword'].updateValueAndValidity();
    });
  }

  register() {
    if (this.registerForm.valid) {
      const formData = { ...this.registerForm.value };
      this.accountService.register(formData).subscribe({
        next: () => {
          this.router.navigateByUrl('/');
        },
        error: error => {
          console.log(error);
        }
      });
    }
  }

  matchValues(matchTo: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const parent = control.parent;
      if (!parent) return null;

      const matchValue = parent.get(matchTo)?.value;
      return control.value === matchValue ? null : { passwordMismatch: true };
    }
  }
}
