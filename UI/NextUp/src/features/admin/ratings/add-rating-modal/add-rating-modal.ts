import { Component, ElementRef, inject, output, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TextInput } from '@shared/components/text-input/text-input';

@Component({
  imports: [ReactiveFormsModule, TextInput],
  selector: 'app-add-rating-modal',
  styleUrl: './add-rating-modal.css',
  templateUrl: './add-rating-modal.html',
})
export class AddRatingModal {
  @ViewChild('addRatingModal') modalRef!: ElementRef<HTMLDialogElement>;
  private fb = inject(FormBuilder);
  protected addRatingForm: FormGroup;
  submitData = output<FormData>();

  constructor() {
    this.addRatingForm = this.fb.group({
      rating: ['', Validators.required],
      igdbId: [null as number | null, [Validators.required, Validators.pattern(/^[0-9]+$/)]],
      image: [null as File | null, Validators.required]
    });
  }

  open() {
    this.modalRef.nativeElement.showModal();
  }

  close() {
    this.addRatingForm.reset();
    this.modalRef.nativeElement.close();
  }

  submit() {
    if (this.addRatingForm.invalid) return;

    const formData = new FormData();
    formData.append('rating', this.addRatingForm.value.rating!);
    formData.append('igdbId', this.addRatingForm.value.igdbId!);
    formData.append('imageUpload', this.addRatingForm.value.image!);
    
    this.submitData.emit(formData);
    this.close();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (!input.files?.length) return;

    const selectedFile = input.files[0];
    const form = this.addRatingForm;

    form.patchValue({ image: selectedFile });
    form.get('image')?.updateValueAndValidity();
  }
}
