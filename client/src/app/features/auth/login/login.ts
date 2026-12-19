import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { LoginRequest } from '../models/requests';
import { TextInput } from '@shared/components/text-input/text-input';
import { RouterLink } from '@angular/router';

@Component({
  imports: [ReactiveFormsModule, TextInput, RouterLink],
  selector: 'app-login',
  styleUrl: './login.scss',
  templateUrl: './login.html',
})
export class Login {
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

    }
  }
}
