import { Injectable } from '@angular/core';
import { Clinic } from '../../data/interfaces/clinic';
import { Observable, of } from 'rxjs';

import { catchError, tap } from 'rxjs/operators';
import { throwError } from 'rxjs';

import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class ClinicService {
  private apiUrl: string = environment.apiBaseUrl;
  private httpOptions = {
    withCredentials: true,
  };

  constructor(private http: HttpClient, private router: Router) { }

  private clinics: Clinic[] = [
    {
      id: 1,
      name: 'Hendrick Clinic',
      distance: 21.3,
      stars: 4.7,
      description: 'Lorem ipsum ...',
    },
    {
      id: 1,
      name: 'Hendrick Clinic',
      distance: 21.3,
      stars: 4.7,
      description: 'Lorem ipsum ...',
    },
    {
      id: 1,
      name: 'Hendrick Clinic',
      distance: 21.3,
      stars: 4.7,
      description: 'Lorem ipsum ...',
    },
  ];

  public getClinics(): Observable<Clinic[]> {
    return of(this.clinics);
  }

  getClinicById(id: number): Clinic | undefined {
    return this.clinics.find((clinic) => clinic.id === id);
  }

  public getPatientClinics(
    bsn: number,
    page: number,
    itemsPerPage: number
  ): Observable<Clinic[]> {
    return this.http
      .get<Clinic[]>(
        `${this.apiUrl}/api/patient/prescription/${bsn}?PageNumber=${page}&PageSize=${itemsPerPage}`
      )
      .pipe(
        tap((response) => {
          console.log('check', response);
        }),
        catchError((error) => {
          console.error('Error occurred while making POST request:', error);
          return throwError(
            'Something went wrong with the POST request. Please try again later.'
          );
        })
      );
  }
}
