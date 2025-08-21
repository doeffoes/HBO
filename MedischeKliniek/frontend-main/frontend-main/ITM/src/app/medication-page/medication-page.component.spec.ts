import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MedicationPageComponent } from './medication-page.component';
import { HttpClientTestingModule } from '@angular/common/http/testing';
import { MedicationService } from '../service/medication-service/medication.service';
import { CookieService } from 'ngx-cookie-service';
import { of } from 'rxjs';

describe('MedicationPageComponent', () => {
  let component: MedicationPageComponent;
  let fixture: ComponentFixture<MedicationPageComponent>;
  let cookieService: CookieService;
  let medicationService: MedicationService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      declarations: [MedicationPageComponent],
      providers: [MedicationService, CookieService],
    }).compileComponents();

    fixture = TestBed.createComponent(MedicationPageComponent);
    component = fixture.componentInstance;
    medicationService = TestBed.inject(MedicationService);
    cookieService = TestBed.inject(CookieService);
    fixture.detectChanges();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should set a test cookie on initialization', () => {
    spyOn(cookieService, 'set');
    component.ngOnInit();
    expect(cookieService.set).toHaveBeenCalledWith(
      'sid',
      '007',
      jasmine.objectContaining({ path: '/' })
    );
  });

  it('should load more medications on scroll to bottom', () => {
    spyOn(medicationService, 'getMedications').and.returnValue(of([]));
    component.setPage(1);

    component.onWindowScroll();
    expect(component.getPage()).toBe(2);
    expect(medicationService.getMedications).toHaveBeenCalledWith(
      component.getLimit(),
      2,
      ''
    );
  });
});
