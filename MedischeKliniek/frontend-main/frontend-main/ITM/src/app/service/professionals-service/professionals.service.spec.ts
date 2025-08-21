import { TestBed } from '@angular/core/testing';
import { ProfessionalsService } from './professionals.service';
import {
  HttpTestingController,
  HttpClientTestingModule,
} from '@angular/common/http/testing';
import { Professional } from '../../data/interfaces/professionals';

describe('ProfessionalsService', () => {
  let service: ProfessionalsService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ProfessionalsService],
    });
    service = TestBed.inject(ProfessionalsService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch a professional by patient BSN', (done) => {
    const mockProfessional: Professional = {
      lastName: 'John Doe',
      specialties: 'Cardiology',
      firstName: '',
      bigNumber: 0,
      reviewRating: 0,
      contactEmail: '',
      officePhone: '',
    };
    const patientBSN = 123456;

    service
      .getProfessionalByPatientBSN(patientBSN)
      .subscribe((professional) => {
        expect(professional).toEqual(mockProfessional);
        done();
      });

    const req = httpMock.expectOne(
      `${service['apiUrl']}/api/MedicalProfessionals/${patientBSN}`
    );
    expect(req.request.method).toBe('GET');
    req.flush(mockProfessional);
  });

  it('should handle error when fetching a professional by patient BSN', (done) => {
    const patientBSN = 123456;

    service.getProfessionalByPatientBSN(patientBSN).subscribe(
      () => fail('expected an error, not professionals'),
      (error) => {
        expect(error.status).toBe(404);
        done();
      }
    );

    const req = httpMock.expectOne(
      `${service['apiUrl']}/api/MedicalProfessionals/${patientBSN}`
    );
    expect(req.request.method).toBe('GET');
    req.flush('Invalid request parameters', {
      status: 404,
      statusText: 'Not Found',
    });
  });
});
