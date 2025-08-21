import { Component } from '@angular/core';
import { FaIconLibrary } from '@fortawesome/angular-fontawesome';
import { faArrowLeft } from '@fortawesome/free-solid-svg-icons';
import { CreateReviewService } from '../service/create-review-service/create-review.service';
import { ReviewProfessional } from '../data/interfaces/reviewProfessional';
import { ReviewOverviewService } from '../service/review-overview-service/review-overview.service';
import { OverviewReview } from '../data/interfaces/overviewReview';

@Component({
  selector: 'app-review-overview',
  standalone: false,
  templateUrl: './review-overview.component.html',
  styleUrl: './review-overview.component.css',
})
export class ReviewOverviewComponent {
  medicalProfessionals: ReviewProfessional[] = [];
  private _bsn: number | undefined;

  
  public get bsn(): number | undefined {
    return this._bsn;
  }
  public set bsn(value: number | undefined) {
    this._bsn = value;
  }
  reviews: OverviewReview[] = [];
  averageRating: number = 0;
  selectedDoctor: ReviewProfessional | null = null;

  constructor(
    library: FaIconLibrary,
    private createReviewService: CreateReviewService,
    private reviewOverviewService: ReviewOverviewService
  ) {
    library.addIcons(faArrowLeft);
  }

  public ngOnInit(): void {
    this.getProffesionals();
  }

  public getReviews(_bsn: number) {
    this.reviewOverviewService.getReviewsByBsn(_bsn).subscribe(
      (info) => {
        this.reviews =
          info && info.length > 0
            ? info.map((review) => ({
                ...review,
                formattedDate: this.formatDate(review.date),
              }))
            : [];

        this.calculateAverageRating(info); 
      },
      (error) => {
        console.log(error);
      }
    );
  }

  public onDoctorSelected(event: Event): void {
    const target = event.target as HTMLSelectElement;
    const selectedValue = target.value;

    if (selectedValue) {
      const bsn = parseInt(selectedValue, 10);
      this.selectedDoctor =
        this.medicalProfessionals.find((doctor) => doctor.user.bsn === bsn) ||
        null;
      this.getReviews(bsn);
    } else {
      this.reviews = [];
      this.selectedDoctor = null;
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

  private formatDate(date: string | Date): string {
    const dateObj = typeof date === 'string' ? new Date(date) : date;
    return dateObj.toLocaleDateString('en-GB', {
      day: '2-digit',
      month: 'long',
      year: 'numeric',
    });
  }

  private calculateAverageRating(reviews: OverviewReview[]): void {
    if (!reviews || reviews.length === 0) {
      this.averageRating = 0;
      return;
    }
    const totalRating = reviews.reduce((sum, review) => sum + review.rating, 0);
    this.averageRating = totalRating / reviews.length;
  }
}
