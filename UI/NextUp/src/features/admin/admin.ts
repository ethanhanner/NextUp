import { Component } from '@angular/core';
import { Ratings } from './ratings/ratings';

@Component({
  imports: [Ratings],
  selector: 'app-admin',
  styleUrl: './admin.css',
  templateUrl: './admin.html',
})
export class Admin {}
