import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SignupData } from '../../data/interfaces/signupData';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class SignupService {
  private apiUrl: string = environment.apiBaseUrl;
  private httpOptions = {
    headers: new HttpHeaders({
      'Content-Type': 'application/json-patch+json',
      Accept: '*/*',
    }),
    withCredentials: true,
  };

  constructor(private http: HttpClient) { }

  public registerUser(userData: SignupData): Observable<unknown> {
    return this.http.post(
      `${this.apiUrl}/api/account/register`,
      userData,
      this.httpOptions
    );
  }
}
