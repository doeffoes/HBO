import { Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Router } from '@angular/router';
import { Review } from '../../data/interfaces/review';
import { ReviewProfessional } from '../../data/interfaces/reviewProfessional';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class CreateReviewService {
  private apiUrl = `${environment.apiBaseUrl}/api`; // URL of your backend API

  private httpOptions = {
    headers: new HttpHeaders({
      'Content-Type': 'application/json',
      Accept: '*/*',
    }),
    withCredentials: true,
  };

  constructor(private http: HttpClient, private router: Router) {}

  public createReview(review: Review): Observable<Review> {
    return this.http
      .post<Review>(`${this.apiUrl}/review/create`, review, this.httpOptions)
      .pipe(
        tap(() => {
          console.log('Review created successfully');
          this.router.navigate(['/review-overview']);
        }),
        catchError((error) => {
          console.error('Error occurred:', error);
          const errorMessage =
            error.status === 500
              ? 'Internal Server Error. Please contact support.'
              : 'An unexpected error occurred. Please try again later.';
              return throwError(() => new Error(errorMessage));
        })
      );
  }

  public getMedicalProfessionals(): Observable<ReviewProfessional[]> {
    return this.http
      .get<ReviewProfessional[]>(`${this.apiUrl}/review/medicalprofessional`, this.httpOptions)
      .pipe(
        catchError((error) => {
          console.error('Error occurred:', error);
          const errorMessage =
            error.status === 500
              ? 'Internal Server Error. Please contact support.'
              : 'An unexpected error occurred. Please try again later.';
              return throwError(() => new Error(errorMessage));
        })
      );
  }
}
