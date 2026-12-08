import { Component, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TextInput } from '@shared/components/text-input/text-input';
import { AdminService } from '../admin-service';
import { ToastService } from '@core/notifications/toast-service';

@Component({
  imports: [ReactiveFormsModule, TextInput],
  selector: 'app-ratings',
  styleUrl: './ratings.css',
  templateUrl: './ratings.html',
})
export class Ratings {
  private adminService = inject(AdminService);
  private toastService = inject(ToastService);
  private fb = inject(FormBuilder);
  protected addRatingForm: FormGroup;

  constructor() {
    this.addRatingForm = this.fb.group({
      rating: ['', Validators.required],
      igdbId: [null as number | null, [Validators.required, Validators.pattern(/^[0-9]+$/)]],
      image: [null as File | null, Validators.required]
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const selectedFile = input.files[0];
      this.addRatingForm.patchValue({ image: selectedFile });
      this.addRatingForm.get('image')?.updateValueAndValidity();
    }
  }

  onSubmitNewRating(): void {
    if (this.addRatingForm.invalid) return;

    const formData = new FormData();
    formData.append('rating', this.addRatingForm.value.rating!);
    formData.append('igdbId', this.addRatingForm.value.igdbId!);
    formData.append('imageUpload', this.addRatingForm.value.image!);

    this.adminService.addAgeRating(formData).subscribe({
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
