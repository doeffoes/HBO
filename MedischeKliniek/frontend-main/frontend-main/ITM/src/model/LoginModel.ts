import { ILoginRequest } from '../app/data/interfaces/login-request';

export class LoginModel {
  private _Username: string;
  private _Password: string;
  private _PasswordErrorMessage: string;
  private _UsernameErrorMessage: string;

  public get Username(): string {
    return this._Username;
  }
  public set Username(value: string) {
    this._Username = value;
  }

  public get PasswordErrorMessage(): string {
    return this._PasswordErrorMessage;
  }
  public set PasswordErrorMessage(value: string) {
    this._PasswordErrorMessage = value;
  }
  public get UsernameErrorMessage(): string {
    return this._UsernameErrorMessage;
  }
  public set UsernameErrorMessage(value: string) {
    this._UsernameErrorMessage = value;
  }
  public get Password(): string {
    return this._Password;
  }
  public set Password(value: string) {
    this._Password = value;
  }

  constructor(username: string = '', password: string = '') {
    this._Username = username;
    this._Password = password;
    this._UsernameErrorMessage = '';
    this._PasswordErrorMessage = '';
  }

  private ValidateUsername(): string {
    if (!this._Username) {
      return 'Username is required';
    } else if (this._Username.length < 3) {
      return 'Username should be at least 3 characters';
    }
    return '';
  }

  private ValidatePassword(): string {
    if (!this._Password) {
      return 'Password is required';
    } else if (this._Password.length < 3) {
      return 'Password should be at least 3 characters';
    }
    return '';
  }

  public ValidateCredentials(): boolean {
    this._UsernameErrorMessage = this.ValidateUsername();
    this.PasswordErrorMessage = this.ValidatePassword();

    if (this._UsernameErrorMessage || this._PasswordErrorMessage) {
      return false;
    }

    this.resetErrors();
    return true;
  }

  public Reset(): void {
    this._Username = '';
    this._Password = '';
    this._UsernameErrorMessage = '';
    this._PasswordErrorMessage = '';
  }
  private resetErrors(): void {
    this._UsernameErrorMessage = '';
    this._PasswordErrorMessage = '';
  }

  public CreateLoginRequest(): ILoginRequest {
    return { username: this._Username, password: this._Password };
  }
}
