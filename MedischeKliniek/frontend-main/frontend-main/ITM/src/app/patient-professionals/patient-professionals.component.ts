import { Component, OnInit } from '@angular/core';
import { ProfessionalsService } from '../service/professionals-service/professionals.service';
import { Professional } from '../data/interfaces/professionals';
import { LoginService } from '../service/login-service/login.service';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs';

@Component({
  selector: 'app-patient-professionals',
  standalone: false,
  templateUrl: './patient-professionals.component.html',
  styleUrls: ['./patient-professionals.component.css']
})
export class PatientProfessionalsComponent implements OnInit {

  professionals: Professional[] = [];
  selectedProfessional?: Professional;
  private _patientBSN!: number;
  public errorMessage: string = '';

  constructor(private professionalService: ProfessionalsService,
    private loginService: LoginService
  ) { }

  ngOnInit(): void {
    this.checkSessionAndLoadProfessionals();
  }


  checkSessionAndLoadProfessionals() {
    this.loginService.checkSession().subscribe(isLoggedIn => {
      if (isLoggedIn) {
        this.loginService.getLoggedInUser().subscribe((user: { bsn: number; patientName: string }) => {
          this._patientBSN = user.bsn;
          this.loadProfessionals(this._patientBSN);
        });
      } else {
        console.error('User is not logged in');
        // Redirect to login page or show an error message
      }
    });
  }

  loadProfessionals(patientBSN: number) {
    this.professionalService.getProfessionalByPatientBSN(patientBSN)
      .pipe(
        catchError((error) => {
          if (error.status === 404) {
            this.errorMessage = 'U heeft nog geen gerelateerde professionals';
          } else {
            this.errorMessage = 'Er is een fout opgetreden bij het ophalen van het medisch dossier';
          }
          return of(null);
        })
      )
      .subscribe((data: Professional | null) => {
        if (data) {
          this.professionals = [data];
        } else {
          this.professionals = [];
        }
      });
  }

  onselect(professional: Professional) {
    this.selectedProfessional = professional;
  }
}