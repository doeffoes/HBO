import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Professional } from '../../data/interfaces/professionals';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment.development';
@Injectable({
  providedIn: 'root',
})
export class ProfessionalsService {
  private apiUrl: string = environment.apiBaseUrl;

  constructor(private http: HttpClient) { }

  getProfessionalByPatientBSN(patientBSN: number): Observable<Professional> {
    return this.http.get<Professional>(
      `${this.apiUrl}/api/MedicalProfessionals/${patientBSN}`
    );
  }
}
