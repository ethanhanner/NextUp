import { Component, inject } from '@angular/core';
import { AccountService } from '../account-service';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoginRequest } from '../account-models';
import { TextInput } from '../../../shared/components/text-input/text-input';
import { Router, RouterLink } from '@angular/router';
import { ToastService } from '../../../core/notifications/toast-service';

@Component({
  imports: [ReactiveFormsModule, TextInput, RouterLink],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  protected accountService = inject(AccountService);
  private toastService = inject(ToastService);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  protected loginReq = {} as LoginRequest;
  protected loginForm: FormGroup;

  constructor() {
    this.loginForm = this.fb.group({
      userName: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  login() {
    if (this.loginForm.valid) {
      const formData = { ...this.loginForm.value };
      this.accountService.login(formData).subscribe({
        next: () => {
          this.toastService.success('Logged in successfully');
          this.router.navigateByUrl('/');  
        },
        error: error => {
          this.toastService.error(error.error);
          console.log(error);
        }
      });
    }
  }
}
