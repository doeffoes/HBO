import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ClinicService } from '../service/clinic-service/clinic.service';
import { Clinic } from '../data/interfaces/clinic';

@Component({
  selector: 'app-detail-clinic',
  standalone: false,
  templateUrl: './detail-clinic.component.html',
  styleUrl: './detail-clinic.component.css'
})
export class DetailClinicComponent {
  clinic: Clinic | undefined;

  constructor(
    private route: ActivatedRoute,
    private clinicService: ClinicService
  ) {}

  ngOnInit(): void {
    // Get the clinic ID from the route parameters
    const clinicId = this.route.snapshot.paramMap.get('id');

    if (clinicId) {
      // Fetch the clinic details using the ID
      this.clinic = this.clinicService.getClinicById(parseInt(clinicId));
    }
  }
}
