import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { MedicalrecordService } from './medicalrecord.service';
import { environment } from '../../../environments/environment.development';
import { MedicalRecord } from '../../data/interfaces/medicalrecord';

describe('MedicalrecordService', () => {
  let service: MedicalrecordService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [MedicalrecordService]
    });

    service = TestBed.inject(MedicalrecordService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should fetch medical record by patient BSN', () => {
    const patientBSN = 123456789;
    const mockMedicalRecord: MedicalRecord = {
      patientBSN: patientBSN,
      patientName: 'John Doe',
      medicalProfessionalName: 'Dr. Smith',
      dateOfRecord: new Date(),
      diagnosis: 'Test Diagnosis',
      treatment: 'Test Treatment',
      medicationsPrescribed: 'Test Medication',
      testResults: 'Test Results',
      followUpRecommendations: 'Test Follow-Up'
    };

    service.getMedicalRecordByPatientBSN(patientBSN).subscribe(record => {
      expect(record).toEqual(mockMedicalRecord);
    });

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/api/medicalrecord/patient/${patientBSN}`);
    expect(req.request.method).toBe('GET');
    req.flush(mockMedicalRecord);
  });
});
