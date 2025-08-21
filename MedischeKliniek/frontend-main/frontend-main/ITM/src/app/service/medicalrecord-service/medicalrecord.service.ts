import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { MedicalRecord } from '../../data/interfaces/medicalrecord';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class MedicalrecordService {

  private apiUrl: string = environment.apiBaseUrl;

  constructor(private httpclient: HttpClient) { }

  getMedicalRecordByPatientBSN(patientBSN: number): Observable<MedicalRecord> {
    return this.httpclient.get<MedicalRecord>(`${this.apiUrl}/api/medicalrecord/patient/${patientBSN}`);
  }
}
