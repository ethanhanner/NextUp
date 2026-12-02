import { Component } from '@angular/core';
import { Register } from '../account/register/register';

@Component({
  imports: [Register],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {}
