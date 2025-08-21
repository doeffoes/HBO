import { TestBed } from '@angular/core/testing';
import {
  HttpClientTestingModule,
  HttpTestingController,
} from '@angular/common/http/testing';
import { Router } from '@angular/router';
import { LoginService } from './login.service';
import { ILoginRequest } from '../../data/interfaces/login-request';
import { ILoginResponse } from '../../data/interfaces/login-response';
import { environment } from '../../../environments/environment.development';

describe('LoginService', () => {
  let service: LoginService;
  let httpMock: HttpTestingController;
  let router: Router;

  beforeEach(() => {
    const routerSpy = jasmine.createSpyObj('Router', ['navigate']);

    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [LoginService, { provide: Router, useValue: routerSpy }],
    });
    service = TestBed.inject(LoginService);
    httpMock = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should login successfully', () => {
    const loginRequest: ILoginRequest = { username: 'test', password: 'test' };
    const loginResponse: ILoginResponse = { SessionID: '12345' };

    service.login(loginRequest).subscribe((response) => {
      expect(response).toEqual(loginResponse);
    });

    const req = httpMock.expectOne(
      `${environment.apiBaseUrl}/api/account/login`
    );
    expect(req.request.method).toBe('POST');
    req.flush(loginResponse);
  });

  it('should check session successfully', () => {
    service.checkSession().subscribe((response) => {
      expect(response).toBeTrue();
    });

    const req = httpMock.expectOne(
      `${environment.apiBaseUrl}/api/account/check-session`
    );
    expect(req.request.method).toBe('GET');
    req.flush(true);
  });

  it('should get logged in user successfully', () => {
    const user = { bsn: 123456789, patientName: 'John Doe' };

    service.getLoggedInUser().subscribe((response) => {
      expect(response).toEqual(user);
    });

    const req = httpMock.expectOne(
      `${environment.apiBaseUrl}/api/account/user`
    );
    expect(req.request.method).toBe('GET');
    req.flush(user);
  });

  it('should logout successfully', () => {
    service.logout();

    const req = httpMock.expectOne(
      `${environment.apiBaseUrl}/api/account/logout`
    );
    expect(req.request.method).toBe('POST');
    req.flush({});

    expect(router.navigate).toHaveBeenCalledWith(['/login']);
  });
});
