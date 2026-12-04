import { Component, inject } from '@angular/core';
import { AccountService } from '../account-service';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoginRequest } from '../account-models';
import { TextInput } from '../../../shared/components/text-input/text-input';
import { Router } from '@angular/router';

@Component({
  imports: [ReactiveFormsModule, TextInput],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  private accountService = inject(AccountService);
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
          this.router.navigateByUrl('/');  
        },
        error: error => {
          console.log(error);
        }
      });
    }
  }
}
