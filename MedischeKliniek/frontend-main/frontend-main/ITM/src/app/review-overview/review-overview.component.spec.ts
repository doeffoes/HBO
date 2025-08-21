import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ReviewOverviewComponent } from './review-overview.component';
import { FormsModule } from '@angular/forms';
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { CreateReviewService } from '../service/create-review-service/create-review.service';
import { ReviewOverviewService } from '../service/review-overview-service/review-overview.service';
import { of } from 'rxjs';

describe('ReviewOverviewComponent', () => {
  let component: ReviewOverviewComponent;
  let fixture: ComponentFixture<ReviewOverviewComponent>;
  let reviewOverviewServiceSpy: jasmine.SpyObj<ReviewOverviewService>;

  beforeEach(async () => {
    const createReviewSpy = jasmine.createSpyObj('CreateReviewService', ['getMedicalProfessionals']);
    const reviewOverviewSpy = jasmine.createSpyObj('ReviewOverviewService', ['getReviewsByBsn']);

    // Setup the spy to return an observable with mock data
    createReviewSpy.getMedicalProfessionals.and.returnValue(of([
      {
        user: {
          bsn: 1,
          firstName: 'John',
          middlename: 'A.',
          lastName: 'Doe',
          dateOfBirth: '1980-01-01'
        },
        BIGNumber: 1234567890,
        yearsOfExperience: 10
      },
      {
        user: {
          bsn: 2,
          firstName: 'Jane',
          middlename: 'B.',
          lastName: 'Smith',
          dateOfBirth: '1985-02-15'
        },
        BIGNumber: 9876543210,
        yearsOfExperience: 5
      }
    ]));

    await TestBed.configureTestingModule({
      declarations: [ReviewOverviewComponent],
      imports: [FormsModule, HttpClientTestingModule, FontAwesomeModule],
      schemas: [CUSTOM_ELEMENTS_SCHEMA],
      providers: [
        { provide: CreateReviewService, useValue: createReviewSpy },
        { provide: ReviewOverviewService, useValue: reviewOverviewSpy }
      ]
    })
      .compileComponents();

    fixture = TestBed.createComponent(ReviewOverviewComponent);
    component = fixture.componentInstance;
    reviewOverviewServiceSpy = TestBed.inject(ReviewOverviewService) as jasmine.SpyObj<ReviewOverviewService>;
    fixture.detectChanges();
  });

  it('should initialize medicalProfessionals on component init', () => {
    
    component.ngOnInit();
    fixture.detectChanges();

    
    expect(component.medicalProfessionals.length).toBe(2);
    expect(component.medicalProfessionals[0].user.firstName).toBe('John');
    expect(component.medicalProfessionals[1].user.firstName).toBe('Jane');
  });

  it('should update selected doctor and fetch reviews when a doctor is selected', () => {
    const mockReviews = [
      { firstname: 'Patient 1', rating: 5, message: 'Great doctor!', date: new Date('2024-12-10'), formattedDate: '10 December 2024' },
      { firstname: 'Patient 2', rating: 4, message: 'Good service.', date: new Date('2024-12-09'), formattedDate: '9 December 2024' }
    ];

    // Mock the reviews service
    reviewOverviewServiceSpy.getReviewsByBsn.and.returnValue(of(mockReviews));

    component.ngOnInit();
    fixture.detectChanges();

    // Simulate selecting the doctor with bsn 1
    const select = fixture.debugElement.nativeElement.querySelector('#professional');
    select.value = '1';
    select.dispatchEvent(new Event('change'));

    fixture.detectChanges();

    // Check if the selectedDoctor was updated
    expect(component.selectedDoctor?.user.firstName).toBe('John');
    expect(component.selectedDoctor?.user.lastName).toBe('Doe');

    // Check if reviews were fetched
    expect(component.reviews.length).toBe(2);
    expect(component.reviews[0].firstname).toBe('Patient 1');
    expect(component.reviews[1].firstname).toBe('Patient 2');
  });
});
