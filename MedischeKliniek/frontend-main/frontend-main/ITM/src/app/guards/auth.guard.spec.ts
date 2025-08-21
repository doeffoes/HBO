// import { TestBed } from '@angular/core/testing';
// import { Router } from '@angular/router';
// import { HttpClientTestingModule } from '@angular/common/http/testing';
// import { AuthGuard } from './auth.guard';
// import { LoginService } from '../service/login-service/login.service';

// describe('AuthGuard', () => {
//     let authGuard: AuthGuard;

//     beforeEach(() => {
//         TestBed.configureTestingModule({
//             imports: [HttpClientTestingModule],
//             providers: [
//                 AuthGuard,
//                 LoginService,
//                 { provide: Router, useValue: jasmine.createSpyObj('Router', ['navigate']) }
//             ]
//         });

//         authGuard = TestBed.inject(AuthGuard);
//     });

//     it('should be created', () => {
//         expect(authGuard).toBeTruthy();
//     });
// });