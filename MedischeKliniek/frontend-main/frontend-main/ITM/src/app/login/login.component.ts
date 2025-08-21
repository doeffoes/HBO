import { Component, OnInit } from '@angular/core';
import { LoginService } from '../service/login-service/login.service';
import { Router } from '@angular/router';
import { LoginModel } from '../../model/LoginModel';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent implements OnInit {
  private _loginModel: LoginModel = new LoginModel();
  private _succesRegister: boolean = false;
  private _loginError: string = '';

  public get loginModel(): LoginModel {
    return this._loginModel;
  }
  public set loginModel(value: LoginModel) {
    this._loginModel = value;
  }
  public get succesRegister(): boolean {
    return this._succesRegister;
  }
  public set succesRegister(value: boolean) {
    this._succesRegister = value;
  }
  public get loginError(): string {
    return this._loginError;
  }
  public set loginError(value: string) {
    this._loginError = value;
  }

  constructor(private loginService: LoginService, private router: Router) {}

  updateUsername(username: string): void {
    this.loginModel.Username = username;
  }

  updatePassword(password: string): void {
    this.loginModel.Password = password;
  }

  public ngOnInit() {
    this.loginService.checkSession().subscribe({
      next: (isLoggedIn) => {
        if (isLoggedIn) {
          this.router.navigate(['/overview']);
        }
      },
    });
  }

  public LogIn() {
    this.loginError = '';

    if (!this.loginModel.ValidateCredentials()) return;

    this.loginService.login(this.loginModel.CreateLoginRequest()).subscribe({
      error: (error) => {
        if (error.status === 401 || error.status === 404) {
          this.loginError = 'Not valid credentials';
        } else if (error.status === 500) {
          this.loginError = 'Something went wrong, please try again later';
        } else {
          this.loginError = 'An unexpected error occurred';
        }
      },
      complete: () => {
        this.router.navigate(['/overview']);
      },
    });
  }
}
