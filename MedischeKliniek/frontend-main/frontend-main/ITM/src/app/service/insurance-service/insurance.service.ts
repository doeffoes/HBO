import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';
import { HttpClient } from '@angular/common/http';
import { catchError, Observable, throwError } from 'rxjs';
import { IHealthInsurancePolicyResponse } from '../../data/interfaces/insurance-response';

@Injectable({
  providedIn: 'root',
})
export class InsuranceService {
  private apiUrl: string = environment.apiBaseUrl;
  private httpOptions = {
    withCredentials: true,
  };

  constructor(private http: HttpClient) {}

  public getInsuranceInformation(): Observable<IHealthInsurancePolicyResponse> {
    const url: string = `${this.apiUrl}/api/dashboard/insurance`;
    return this.http
      .get<IHealthInsurancePolicyResponse>(url, this.httpOptions)
      .pipe(
        catchError((error) => {
          console.error('Fetching insurance information failed:', error);
          return throwError(() => error);
        })
      );
  }
}
