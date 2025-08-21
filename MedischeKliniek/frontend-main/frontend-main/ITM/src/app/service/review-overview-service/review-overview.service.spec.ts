import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { ReviewOverviewService } from './review-overview.service';
import { OverviewReview } from '../../data/interfaces/overviewReview';
import { environment } from '../../../environments/environment.development';

describe('ReviewOverviewService', () => {
  let service: ReviewOverviewService;
  let httpMock: HttpTestingController;

  const apiUrl = `${environment.apiBaseUrl}/api`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ReviewOverviewService],
    });
    service = TestBed.inject(ReviewOverviewService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify(); // Ensure no outstanding requests remain
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch reviews for a valid BSN', () => {
    const bsn = 123456789;

    const mockReviews: OverviewReview[] = [
      {
        firstname: 'John',
        rating: 4,
        message: 'Great service!',
        date: new Date('2024-12-01'), // Use Date object
        formattedDate: '1 December 2024',
      },
      {
        firstname: 'Jane',
        rating: 5,
        message: 'Excellent experience!',
        date: new Date('2024-12-05'), // Use Date object
        formattedDate: '5 December 2024',
      },
    ];

    service.getReviewsByBsn(bsn).subscribe((reviews) => {
      expect(reviews.length).toBe(2); // Ensure two reviews are fetched
      expect(reviews).toEqual(mockReviews); // Verify data matches mockReviews
    });

    const req = httpMock.expectOne(`${apiUrl}/review/all/${bsn}`);
    expect(req.request.method).toBe('GET');
    req.flush(mockReviews); // Simulate server response with mock data
  });

  it('should return an empty array when no reviews exist for a BSN', () => {
    const bsn = 987654321;

    service.getReviewsByBsn(bsn).subscribe((reviews) => {
      expect(reviews.length).toBe(0); // Ensure no reviews are returned
      expect(reviews).toEqual([]); // Verify the response is an empty array
    });

    const req = httpMock.expectOne(`${apiUrl}/review/all/${bsn}`);
    expect(req.request.method).toBe('GET');
    req.flush([]); // Simulate server response with an empty array
  });

  it('should handle server errors gracefully', () => {
    const bsn = 123456789;

    service.getReviewsByBsn(bsn).subscribe(
      () => fail('Expected an error, but got a successful response'),
      (error) => {
        expect(error.message).toBe('Something went wrong with the GET request. Please try again later.');
      }
    );

    const req = httpMock.expectOne(`${apiUrl}/review/all/${bsn}`);
    expect(req.request.method).toBe('GET');
    req.flush(
      { message: 'Internal Server Error' }, 
      { status: 500, statusText: 'Internal Server Error' } // Simulate a 500 error
    );
  });
});