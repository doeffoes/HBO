import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, of, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { environment } from '../../../environments/environment.development';
import { ILoginRequest } from '../../data/interfaces/login-request';
import { ILoginResponse } from '../../data/interfaces/login-response';

@Injectable({
  providedIn: 'root',
})
export class LoginService {
  private apiUrl: string = environment.apiBaseUrl;

  private httpOptions = {
    headers: new HttpHeaders({ 'Content-Type': 'application/json' }),
    withCredentials: true,
  };

  constructor(private http: HttpClient, private router: Router) {}

  public login(loginObject: ILoginRequest): Observable<ILoginResponse> {
    const url: string = `${this.apiUrl}/api/account/login`;
    return this.http
      .post<ILoginResponse>(url, loginObject, this.httpOptions)
      .pipe(
        catchError((error) => {
          console.error('Login failed:', error);
          return throwError(() => error);
        })
      );
  }

  //dds
  public checkSession(): Observable<boolean> {
    const url: string = `${this.apiUrl}/api/account/check-session`;
    return this.http.get<boolean>(url, this.httpOptions).pipe(
      catchError((error) => {
        console.error('Fetching session validation failed:', error);
        return of(false);
      })
    );
  }

  public getLoggedInUser(): Observable<{ bsn: number; patientName: string }> {
    const url: string = `${this.apiUrl}/api/account/user`;
    return this.http
      .get<{ bsn: number; patientName: string }>(url, this.httpOptions)
      .pipe(
        catchError((error) => {
          console.error('Fetching logged in user failed:', error);
          return throwError(() => error);
        })
      );
  }

  public logout(): void {
    const url: string = `${this.apiUrl}/api/account/logout`;
    this.http.post(url, {}, this.httpOptions).subscribe({
      next: () => {
        this.router.navigate(['/login']);
      },
      error: (error) => {
        console.error('Logout failed:', error);
      },
    });
  }
}
