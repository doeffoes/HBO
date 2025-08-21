import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { MedicalRecordComponent } from './medical-record.component';
import { MedicalrecordService } from '../service/medicalrecord-service/medicalrecord.service';
import { LoginService } from '../service/login-service/login.service';
import { MedicalRecord } from '../data/interfaces/medicalrecord';

describe('MedicalRecordComponent', () => {
  let component: MedicalRecordComponent;
  let fixture: ComponentFixture<MedicalRecordComponent>;
  let medicalRecordServiceSpy: jasmine.SpyObj<MedicalrecordService>;
  let loginServiceSpy: jasmine.SpyObj<LoginService>;

  beforeEach(async () => {
    medicalRecordServiceSpy = jasmine.createSpyObj('MedicalrecordService', ['getMedicalRecordByPatientBSN']);
    loginServiceSpy = jasmine.createSpyObj('LoginService', ['checkSession', 'getLoggedInUser']);

    await TestBed.configureTestingModule({
      declarations: [MedicalRecordComponent],
      providers: [
        { provide: MedicalrecordService, useValue: medicalRecordServiceSpy },
        { provide: LoginService, useValue: loginServiceSpy }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(MedicalRecordComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load medical record on init if session is valid', () => {
    const mockUser = { bsn: 123456789, patientName: 'John Doe' };
    const mockMedicalRecord: MedicalRecord = {
      patientBSN: mockUser.bsn,
      patientName: 'John Doe',
      medicalProfessionalName: 'Dr. Smith',
      dateOfRecord: new Date(),
      diagnosis: 'Test Diagnosis',
      treatment: 'Test Treatment',
      medicationsPrescribed: 'Test Medication',
      testResults: 'Test Results',
      followUpRecommendations: 'Test Follow-Up'
    };

    loginServiceSpy.checkSession.and.returnValue(of(true));
    loginServiceSpy.getLoggedInUser.and.returnValue(of(mockUser));
    medicalRecordServiceSpy.getMedicalRecordByPatientBSN.and.returnValue(of(mockMedicalRecord));

    component.ngOnInit();

    expect(loginServiceSpy.checkSession).toHaveBeenCalled();
    expect(loginServiceSpy.getLoggedInUser).toHaveBeenCalled();
    expect(medicalRecordServiceSpy.getMedicalRecordByPatientBSN).toHaveBeenCalledWith(mockUser.bsn);
    expect(component.medicalRecord).toEqual(mockMedicalRecord);
  });

  it('should handle error when loading medical record', () => {
    const mockUser = { bsn: 123456789, patientName: 'John Doe' };

    loginServiceSpy.checkSession.and.returnValue(of(true));
    loginServiceSpy.getLoggedInUser.and.returnValue(of(mockUser));
    medicalRecordServiceSpy.getMedicalRecordByPatientBSN.and.returnValue(throwError(() => ({ status: 404 })));

    component.ngOnInit();

    expect(loginServiceSpy.checkSession).toHaveBeenCalled();
    expect(loginServiceSpy.getLoggedInUser).toHaveBeenCalled();
    expect(medicalRecordServiceSpy.getMedicalRecordByPatientBSN).toHaveBeenCalledWith(mockUser.bsn);
    expect(component.errorMessage).toBe('U heeft nog geen medisch dossier');
    expect(component.medicalRecord).toBeNull();
  });

  it('should set active tab', () => {
    component.activeTab = 'medicalHistory';
    expect(component.activeTab).toBe('medicalHistory');
  });

  it('should check if tab is active', () => {
    component.activeTab = 'medicalHistory';
    expect(component.isActiveTab('medicalHistory')).toBeTrue();
    expect(component.isActiveTab('patientInformation')).toBeFalse();
  });
});