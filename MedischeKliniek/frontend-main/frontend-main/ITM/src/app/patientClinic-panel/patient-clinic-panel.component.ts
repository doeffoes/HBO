import { Component, OnInit } from '@angular/core';
import { ClinicService } from '../service/clinic-service/clinic.service';
import { Clinic } from '../data/interfaces/clinic';
import { User } from '../data/interfaces/user';
import { FaIconLibrary } from '@fortawesome/angular-fontawesome';
import { faArrowLeft } from '@fortawesome/free-solid-svg-icons';

@Component({
  selector: 'app-patient-clinic-panel',
  standalone: false,
  templateUrl: './patient-clinic-panel.component.html',
  styleUrls: ['./patient-clinic-panel.component.css'],
})
export class patientClinicpanelComponent implements OnInit {
  user: User = { name: 'Willem Alex', clientNumber: '849885839989' };
  
  currentPage: number = 1; // default to page 1
  itemsPerPage: number = 5; // number of items per page
  bsn: number = 123456789; // BSN of the patient
  totalItems: number = 0; // total number of items from the server

  clinics: Clinic[] = [];

  constructor(private clinicService: ClinicService, library: FaIconLibrary) {
    library.addIcons(faArrowLeft);
  }

  public ngOnInit(): void {
    this.clinicService.getClinics().subscribe((data: Clinic[]) => {
      this.clinics = data;
    });
  }
  // ngOnInit(): void {
  //   this.loadClinics();
  // }

  // loadClinics() {
  //   this.clinicService.getPatientClinics(this.bsn ,this.currentPage, this.itemsPerPage).subscribe(
  //     (data) => {
  //       this.clinics = data; // assign the data to clinics
  //       this.totalItems = 50; // Set this to total items from the backend response if provided
  //     },
  //     (error) => {
  //       console.error('Error loading clinics', error);
  //     }
  //   );
  // }

  // onPageChange(page: number) {
  //   this.currentPage = page;
  //   this.loadClinics(); // Load clinics for the new page
  // }
}
