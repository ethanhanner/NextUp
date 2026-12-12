import { Component, effect, ElementRef, inject, input, output, signal, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { provideIcons, NgIcon } from '@ng-icons/core';
import { lucideCircleX, lucidePencil, lucideSave, lucideX } from '@ng-icons/lucide';
import { AgeRating } from '@core/models/age-rating';
import { TextInput } from '@shared/components/text-input/text-input';

@Component({
  imports: [ReactiveFormsModule, NgIcon, TextInput],
  selector: 'app-rating-details-modal',
  styleUrl: './rating-details-modal.css',
  templateUrl: './rating-details-modal.html',
  providers: [
    provideIcons({
      lucidePencil,
      lucideCircleX,
      lucideX,
      lucideSave
    })
  ]
})
export class RatingDetailsModal {
  @ViewChild('detailsModal') modalRef!: ElementRef<HTMLDialogElement>;
  private fb = inject(FormBuilder);
  protected editRatingForm: FormGroup;
  selectedRating = input<AgeRating | null>(null);
  editMode = signal(false);
  updateData = output<{
    id: number;
    data: FormData;
  }>();

  private originalValues: {
    rating: string;
    igdbId: number;
  } | null = null;

  constructor() {
    this.editRatingForm = this.fb.group({
      rating: ['', Validators.required],
      igdbId: [null as number | null, [Validators.required, Validators.pattern(/^[0-9]+$/)]],
      image: [null as File | null]
    });
    this.editRatingForm.disable();

    effect(() => {
      const rating = this.selectedRating();
      if (!rating) return;

      this.originalValues = {
        rating: rating.rating,
        igdbId: rating.igdbId
      };
      
      this.editRatingForm.reset({
        rating: rating.rating,
        igdbId: rating.igdbId,
        image: null
      });
    });
  }

  enableEditMode() {
    this.editMode.set(true);
    this.editRatingForm.enable();
  }

  cancelEdit() {
    if (!this.originalValues) return;

    this.editRatingForm.reset({
      ...this.originalValues,
      image: null
    });

    this.editRatingForm.disable();
    this.editMode.set(false);
  }

  saveChanges() {
    if (this.editRatingForm.invalid) return;

    const formData = new FormData();
    formData.append('rating', this.editRatingForm.value.rating);
    formData.append('igdbId', this.editRatingForm.value.igdbId);

    if (this.editRatingForm.value.image) {
      formData.append('imageUpload', this.editRatingForm.value.image);
    }

    this.updateData.emit({
      id: this.selectedRating()!.id,
      data: formData
    });
    
    this.editRatingForm.disable();
    this.editMode.set(false);
  }

  open() {
    this.modalRef.nativeElement.showModal();
  }

  close() {
    this.cancelEdit();
    this.modalRef.nativeElement.close();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    const selectedFile = input.files[0];
    const form = this.editRatingForm;

    form.patchValue({ image: selectedFile });
    form.get('image')?.updateValueAndValidity();
  }
}
