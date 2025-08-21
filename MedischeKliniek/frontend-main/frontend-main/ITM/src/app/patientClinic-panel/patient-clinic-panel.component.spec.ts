// patientClinic-panel.component.spec.ts
import { TestBed } from '@angular/core/testing';
import { patientClinicpanelComponent } from './patient-clinic-panel.component';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome'; // Import FontAwesomeModule
import { CUSTOM_ELEMENTS_SCHEMA } from '@angular/core';
import { ClinicService } from '../service/clinic-service/clinic.service';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('patient-clinic-panelComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [patientClinicpanelComponent],
      imports: [FontAwesomeModule, HttpClientTestingModule], // Add FontAwesomeModule and HttpClientTestingModule to imports
      schemas: [CUSTOM_ELEMENTS_SCHEMA], // Add CUSTOM_ELEMENTS_SCHEMA if needed
      providers: [ClinicService], // Add ClinicService to providers
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(patientClinicpanelComponent);
    const component = fixture.componentInstance;
    expect(component).toBeTruthy();
  });
});
