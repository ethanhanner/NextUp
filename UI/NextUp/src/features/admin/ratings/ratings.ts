import { Component, inject, OnInit, signal, ViewChild } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { AdminService } from '../admin-service';
import { ToastService } from '@core/notifications/toast-service';
import { AddRatingModal } from './add-rating-modal/add-rating-modal';
import { AgeRating } from '@core/models/age-rating';

@Component({
  imports: [ReactiveFormsModule, AddRatingModal],
  selector: 'app-ratings',
  styleUrl: './ratings.css',
  templateUrl: './ratings.html',
})
export class Ratings implements OnInit {
  @ViewChild('addRatingModal') addModal!: AddRatingModal;
  private adminService = inject(AdminService);
  private toastService = inject(ToastService);
  protected ratings = signal<AgeRating[]>([]);

  ngOnInit(): void {
    this.getAgeRatings();
  }

  getAgeRatings() {
    this.adminService.getAgeRatings().subscribe({
      next: ratings => this.ratings.set(ratings)
    });
  }

  openAddRatingModal() {
    this.addModal.open();
  }

  onSubmitNewRating(data: FormData): void {
    this.adminService.addAgeRating(data).subscribe({
      next: rating => {
        console.log(rating);
        this.toastService.success('New rating added');
      },
      error: error => {
        console.error(error);
        this.toastService.error('Error adding new rating');
      }
    });
  }
}
