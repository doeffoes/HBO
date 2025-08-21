import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { LoginService } from '../service/login-service/login.service';
import { Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AuthGuard {
  constructor(private router: Router, private loginService: LoginService) {}

  public canActivate(): Observable<boolean> {
    return this.verifyLoggedIn().pipe(
      tap((isLoggedIn) => {
        if (!isLoggedIn) {
          this.router.navigate(['/login']);
        }
      })
    );
  }

  private verifyLoggedIn(): Observable<boolean> {
    return this.loginService.checkSession();
  }
}
