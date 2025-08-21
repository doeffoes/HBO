import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CreateReviewService } from '../service/create-review-service/create-review.service';
import { ReviewProfessional } from '../data/interfaces/reviewProfessional';
import { Review } from '../data/interfaces/review';

@Component({
  selector: 'app-create-review',
  standalone: false,
  templateUrl: './create-review.component.html',
  styleUrls: ['./create-review.component.css'],
})
export class CreateReviewComponent implements OnInit {
  reviewForm!: FormGroup;  // The form group for review data
  private _submitted = false;
  medicalProfessionals: ReviewProfessional[] = [];

  constructor(private fb: FormBuilder, private createReviewService: CreateReviewService) {}

  public get submitted() {
    return this._submitted;
  }
  public set submitted(value) {
    this._submitted = value;
  }

  public ngOnInit(): void {
    this.reviewForm = this.fb.group({
      firstname: ['', Validators.required],
      lastname: ['', Validators.required],
      rating: ['', [Validators.required, Validators.min(1), Validators.max(5)]], // Ensure a number between 1 and 5
      BSN: [null, [Validators.required, Validators.pattern(/^\d+$/)]], // Ensure only numeric values
      professional: ['', Validators.required],
      message: [''],
    });

    this.getProffesionals();
  }

  public onSubmit(): void {
    this.submitted = true;
    if (this.reviewForm.invalid) {
      return;
    }

    if (this.reviewForm.valid) {
      this.createAccount(this.reviewForm);
    } else {
      alert('Please fill in all required fields.');
    }
  }

  public getProffesionals() {
    this.createReviewService.getMedicalProfessionals().subscribe(
      (info) => {
        this.medicalProfessionals = info;
        console.log(this.medicalProfessionals);
      },
      (error) => {
        console.log(error);
      }
    );
  }

  public createAccount(formData: FormGroup) {
    const dbForm = this.dbFormCreate(formData);
    this.createReviewService.createReview(dbForm).subscribe(
      (info) => {
        console.log(info);
        this.reviewForm.reset();
      },
      (error) => {
        console.log(error);
      }
    );
  }

  private dbFormCreate(formData: FormGroup): Review {
    // Convert form data into the Review interface structure
    return {
      Firstname: formData.value.firstname,
      Lastname: formData.value.lastname,
      Rating: Number(formData.value.rating), // Ensure Rating is a number
      PatientBSN: Number(formData.value.BSN), // Ensure BSN is a number
      MedicalProfessionalBSN: Number(formData.value.professional), // Ensure professional BSN is a number
      Message: formData.value.message || '',  // Set default empty string if message is not provided
    };
  }
}
