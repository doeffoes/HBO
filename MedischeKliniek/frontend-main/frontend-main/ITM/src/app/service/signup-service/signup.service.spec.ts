import { TestBed } from '@angular/core/testing';
import {
    HttpClientTestingModule,
    HttpTestingController,
} from '@angular/common/http/testing';
import { SignupService } from './signup.service';
import { environment } from '../../../environments/environment.development';

describe('SignupService', () => {
    let service: SignupService;
    let httpMock: HttpTestingController;

    beforeEach(async () => {
        await TestBed.configureTestingModule({
            imports: [HttpClientTestingModule],
            providers: [SignupService],
        }).compileComponents();

        service = TestBed.inject(SignupService);
        httpMock = TestBed.inject(HttpTestingController);
    });

    afterEach(() => {
        httpMock.verify(); // Verify that no requests are outstanding
    });

    it('should send POST request to register user', () => {
        const mockSignupData = {
            bsn: 123,
            firstName: 'Test',
            lastName: 'User',
            userName: 'testuser',
            profilePicture: 'test.jpg',
            phoneNumber: 1234567890,
            streetName: 'Test Street',
            addressNumber: '123',
            password: 'password123',
            city: 'Test City',
            postalCode: '1234AB',
            countryOfResidence: 'Netherlands',
            insurancePolicy: 'TEST123',
            userType: 0,
            province: 'ProvinceName' // Add the missing property here
        };

        service.registerUser(mockSignupData).subscribe((response) => {
            expect(response).toBeTruthy();
        });

        const req = httpMock.expectOne(
            `${environment.apiBaseUrl}/api/account/register`
        );
        expect(req.request.method).toBe('POST');
        req.flush({});
    });
});