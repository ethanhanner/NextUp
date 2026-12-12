import { Component, inject, OnInit, signal, ViewChild } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { AdminService } from '../admin-service';
import { ToastService } from '@core/notifications/toast-service';
import { AddRatingModal } from './add-rating-modal/add-rating-modal';
import { AgeRating } from '@core/models/age-rating';
import { RatingDetailsModal } from './rating-details-modal/rating-details-modal';

@Component({
  imports: [ReactiveFormsModule, AddRatingModal, RatingDetailsModal],
  selector: 'app-ratings',
  styleUrl: './ratings.css',
  templateUrl: './ratings.html',
})
export class Ratings implements OnInit {
  @ViewChild('addRatingModal') addModal!: AddRatingModal;
  @ViewChild('ratingDetailsModal') private ratingDetailsModal!: RatingDetailsModal;
  private adminService = inject(AdminService);
  private toastService = inject(ToastService);
  protected ratings = signal<AgeRating[]>([]);
  protected selectedRating = signal<AgeRating | null>(null);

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

  openRatingDetailsModal(rating: AgeRating): void {
    this.selectedRating.set(rating);
    this.ratingDetailsModal.open();
  }

  addNewRating(data: FormData): void {
    this.adminService.addAgeRating(data).subscribe({
      next: rating => {
        this.ratings.update(ratings => [...ratings, rating]);
        this.toastService.success('New rating added');
      },
      error: error => {
        console.error(error);
        this.toastService.error('Error adding new rating');
      }
    });
  }

  updateRating(event: { id: number; data: FormData }): void {
    this.adminService.editAgeRating(event.id, event.data).subscribe({
      next: rating => {
        this.ratings.update(ratings =>
          ratings.map(r =>
            r.id === rating.id ? rating : r
          )
        );

        if (this.selectedRating()?.id === rating.id) {
          this.selectedRating.set(rating);
        }

        this.toastService.success('Rating updated');
      },
      error: error => {
        console.error(error);
        this.toastService.error('Error updating rating');
      }
    })
  }
}
