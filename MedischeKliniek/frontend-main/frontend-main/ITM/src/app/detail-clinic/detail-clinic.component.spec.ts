import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailClinicComponent } from './detail-clinic.component';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { ClinicService } from '../service/clinic-service/clinic.service';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('DetailClinicComponent', () => {
  let component: DetailClinicComponent;
  let fixture: ComponentFixture<DetailClinicComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailClinicComponent],
      imports: [FormsModule, HttpClientTestingModule],
      providers: [{ provide: ActivatedRoute, useValue: { snapshot: { paramMap: { get: () => '1' } } } }, ClinicService]
    })
      .compileComponents();

    fixture = TestBed.createComponent(DetailClinicComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
