import { TestBed } from '@angular/core/testing';

import { ClinicService } from './clinic.service';
import { HttpClientTestingModule } from '@angular/common/http/testing';

describe('ClinicService', () => {
  let service: ClinicService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [ClinicService],
    });
    service = TestBed.inject(ClinicService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
