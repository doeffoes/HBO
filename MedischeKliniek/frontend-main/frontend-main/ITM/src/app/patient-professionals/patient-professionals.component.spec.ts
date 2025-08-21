import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { PatientProfessionalsComponent } from './patient-professionals.component';
import { ProfessionalsService } from '../service/professionals-service/professionals.service';

describe('PatientProfessionalsComponent', () => {
  let component: PatientProfessionalsComponent;
  let fixture: ComponentFixture<PatientProfessionalsComponent>;
  let mockProfessionalsService: jasmine.SpyObj<ProfessionalsService>;

  beforeEach(async () => {
    // Maak een mock van ProfessionalsService
    mockProfessionalsService = jasmine.createSpyObj('ProfessionalsService', ['getProfessionalByPatientBSN']);

    await TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      declarations: [PatientProfessionalsComponent],
      providers: [
        { provide: ProfessionalsService, useValue: mockProfessionalsService }
      ]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(PatientProfessionalsComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
