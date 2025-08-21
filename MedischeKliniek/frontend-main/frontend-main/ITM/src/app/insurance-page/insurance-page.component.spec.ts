import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DebugElement } from '@angular/core';
import { By } from '@angular/platform-browser';
import { of, throwError, Observable } from 'rxjs';
import { InsurancePageComponent } from './insurance-page.component';
import { InsuranceService } from '../service/insurance-service/insurance.service';
import { HealthInsurancePolicyModel } from '../../model/insuranceModel';
import { IHealthInsurancePolicyResponse } from '../data/interfaces/insurance-response';

const mockPolicyResponse: IHealthInsurancePolicyResponse = {
  BSN: 123456789,
  policy_number: '12345678',
  provider_name: 'HealthCare Inc.',
  coverage_description: 'Comprehensive health coverage',
  start_date: '2023-01-01',
  end_date: '2023-12-31',
  first_name: 'John',
  middle_names: 'Edward',
  last_name: 'Doe',
};

class MockInsuranceService implements Partial<InsuranceService> {
  getInsuranceInformation(): Observable<IHealthInsurancePolicyResponse> {
    return of(mockPolicyResponse);
  }
}

describe('InsurancePageComponent', () => {
  let component: InsurancePageComponent;
  let fixture: ComponentFixture<InsurancePageComponent>;
  let debugElement: DebugElement;
  let mockInsuranceService: InsuranceService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [InsurancePageComponent],
      providers: [
        { provide: InsuranceService, useClass: MockInsuranceService },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(InsurancePageComponent);
    component = fixture.componentInstance;
    debugElement = fixture.debugElement;
    mockInsuranceService = TestBed.inject(InsuranceService);
  });

  it('should display policy data when available', () => {
    fixture.detectChanges();

    const transformedPolicy = new HealthInsurancePolicyModel(
      mockPolicyResponse
    );

    expect(component.healthInsurancePolicyModel).toEqual(transformedPolicy);

    const fullNameElement = debugElement.query(
      By.css('.full-name-header')
    ).nativeElement;
    const providerNameElement = debugElement.query(
      By.css('.provider-name')
    ).nativeElement;
    const policyNumberElement = debugElement.query(
      By.css('.policy-number')
    ).nativeElement;
    const datesElement = debugElement.query(By.css('.dates')).nativeElement;
    const coverageDescriptionElement = debugElement.query(
      By.css('.coverage-description')
    ).nativeElement;

    expect(fullNameElement.textContent).toContain('John Edward Doe');
    expect(providerNameElement.textContent).toContain('HealthCare Inc.');
    expect(policyNumberElement.textContent).toContain('12345678');
    expect(datesElement.textContent).toContain('01/01/2023 - 31/12/2023');
    expect(coverageDescriptionElement.textContent).toContain(
      'Comprehensive health coverage'
    );
  });

  it('should display an error message if no policy data is available', () => {
    spyOn(mockInsuranceService, 'getInsuranceInformation').and.returnValue(
      throwError(() => ({ status: 404 }))
    );

    fixture.detectChanges();

    expect(component.healthInsurancePolicyModel).toBeUndefined();

    const errorElement = debugElement.query(
      By.css('.insurance-widget h1')
    ).nativeElement;
    expect(errorElement.textContent).toContain(
      'Something went wrong, please try again later'
    );
  });

  it('should handle server errors correct', () => {
    spyOn(mockInsuranceService, 'getInsuranceInformation').and.returnValue(
      throwError(() => ({ status: 500 }))
    );

    fixture.detectChanges();

    expect(component.healthInsurancePolicyModel).toBeUndefined();

    const errorElement = debugElement.query(
      By.css('.insurance-widget h1')
    ).nativeElement;
    expect(errorElement.textContent).toContain(
      'Something went wrong, please try again later'
    );
  });
});
