import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClinicOverviewComponent } from './clinics-overview.component';

describe('ClinicsOverviewComponent', () => {
  let component: ClinicOverviewComponent;
  let fixture: ComponentFixture<ClinicOverviewComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ClinicOverviewComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ClinicOverviewComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
