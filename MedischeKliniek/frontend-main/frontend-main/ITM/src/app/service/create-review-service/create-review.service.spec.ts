import { TestBed } from '@angular/core/testing';
import {
  HttpClientTestingModule,
  HttpTestingController,
} from '@angular/common/http/testing';
import { CreateReviewService } from './create-review.service';
import { Review } from '../../data/interfaces/review';
import { ReviewProfessional } from '../../data/interfaces/reviewProfessional';
import { environment } from '../../../environments/environment.development';

describe('CreateReviewService', () => {
  let service: CreateReviewService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiBaseUrl}/api`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [CreateReviewService],
    });
    service = TestBed.inject(CreateReviewService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify(); // Ensure no outstanding requests remain
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should create a review', () => {
    const mockReview: Review = {
      Firstname: 'John',
      Lastname: 'Doe',
      Rating: 4,
      PatientBSN: 123456789,
      MedicalProfessionalBSN: 987654321,
      Message: 'Great service!',
    };

    service.createReview(mockReview).subscribe((review) => {
      expect(review).toEqual(mockReview);
    });

    const req = httpMock.expectOne(`${apiUrl}/review/create`);
    expect(req.request.method).toBe('POST');
    req.flush(mockReview);
  });

  it('should fetch medical professionals', () => {
    const mockProfessionals: ReviewProfessional[] = [
      {
        BIGNumber: 123456,
        yearsOfExperience: 10,
        user: {
          bsn: 123456789,
          firstName: 'John',
          middlename: 'A.',
          lastName: 'Doe',
          dateOfBirth: '1980-01-01',
        },
      },
      {
        BIGNumber: 654321,
        yearsOfExperience: 15,
        user: {
          bsn: 987654321,
          firstName: 'Jane',
          middlename: 'B.',
          lastName: 'Smith',
          dateOfBirth: '1975-05-05',
        },
      },
    ];

    service.getMedicalProfessionals().subscribe((professionals) => {
      expect(professionals.length).toBe(2);
      expect(professionals).toEqual(mockProfessionals);
    });

    const req = httpMock.expectOne(`${apiUrl}/review/medicalprofessional`);
    expect(req.request.method).toBe('GET');
    req.flush(mockProfessionals);
  });

  it('should handle server errors gracefully on createReview', () => {
    const mockReview: Review = {
      Firstname: 'John',
      Lastname: 'Doe',
      Rating: 4,
      PatientBSN: 123456789,
      MedicalProfessionalBSN: 987654321,
      Message: 'Great service!',
    };

    service.createReview(mockReview).subscribe(
      () => fail('Expected an error, but got a successful response'),
      (error: Error) => {
        expect(error.message).toBe(
          'Internal Server Error. Please contact support.'
        );
      }
    );

    const req = httpMock.expectOne(`${apiUrl}/review/create`);
    expect(req.request.method).toBe('POST');
    req.flush(
      { message: 'Internal Server Error' },
      { status: 500, statusText: 'Internal Server Error' }
    );
  });

  it('should handle server errors gracefully on getMedicalProfessionals', () => {
    service.getMedicalProfessionals().subscribe(
      () => fail('Expected an error, but got a successful response'),
      (error: Error) => {
        expect(error.message).toBe(
          'Internal Server Error. Please contact support.'
        );
      }
    );

    const req = httpMock.expectOne(`${apiUrl}/review/medicalprofessional`);
    expect(req.request.method).toBe('GET');
    req.flush(
      { message: 'Internal Server Error' },
      { status: 500, statusText: 'Internal Server Error' }
    );
  });

  it('should handle network failure gracefully on createReview', () => {
    const mockReview: Review = {
      Firstname: 'John',
      Lastname: 'Doe',
      Rating: 4,
      PatientBSN: 123456789,
      MedicalProfessionalBSN: 987654321,
      Message: 'Great service!',
    };

    service.createReview(mockReview).subscribe(
      () => fail('Expected an error, but got a successful response'),
      (error: Error) => {
        expect(error.message).toBe(
          'An unexpected error occurred. Please try again later.'
        );
      }
    );

    const req = httpMock.expectOne(`${apiUrl}/review/create`);
    req.error(new ErrorEvent('NetworkError'));
  });
});
