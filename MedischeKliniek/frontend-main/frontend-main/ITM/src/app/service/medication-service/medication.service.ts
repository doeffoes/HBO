import { Injectable } from '@angular/core';
import { HttpHeaders, HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { IMedicationResponse } from '../../data/interfaces/Medicationresponse';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class MedicationService {
  private apiUrl: string = environment.apiBaseUrl;

  private httpOptions = {
    headers: new HttpHeaders({ 'Content-Type': 'application/json' }),
    withCredentials: true,
  };

  constructor(private http: HttpClient) { }

  public getMedications(
    limit: number,
    page: number,
    search: string
  ): Observable<IMedicationResponse[]> {
    const url: string = `${this.apiUrl}/api/dashboard/prescription?limit=${limit}&page=${page}&search=${search}`;
    return this.http.get<IMedicationResponse[]>(url, this.httpOptions).pipe(
      catchError((error) => {
        console.error('Fetching medication failed:', error);
        return throwError(() => new Error('Error fetching medications'));
      })
    );
  }
}
