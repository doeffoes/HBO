import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, Observable, throwError } from 'rxjs';
import { OverviewReview } from '../../data/interfaces/overviewReview';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class ReviewOverviewService {
  private apiUrl = `${environment.apiBaseUrl}/api`; // URL of your backend API

  private httpOptions = {
    headers: new HttpHeaders({
      'Content-Type': 'application/json',
      Accept: '*/*',
    }),
    withCredentials: true,
  };

  constructor(private http: HttpClient, private router: Router) {}

  public getReviewsByBsn(bsn: number): Observable<OverviewReview[]> {
    return this.http
      .get<OverviewReview[]>(`${this.apiUrl}/review/all/${bsn}`, this.httpOptions)
      .pipe(
        catchError((error) => {
          console.error('Error occurred while making GET request:', error);
          return throwError(() => new Error('Something went wrong with the GET request. Please try again later.'));
        })
      );
  }
}
