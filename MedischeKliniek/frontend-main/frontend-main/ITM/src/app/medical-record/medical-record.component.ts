import { Component } from '@angular/core';
import { MedicalRecord } from '../data/interfaces/medicalrecord';
import { MedicalrecordService } from '../service/medicalrecord-service/medicalrecord.service';
import { LoginService } from '../service/login-service/login.service';
import { catchError } from 'rxjs/operators';
import { of } from 'rxjs'

@Component({
  selector: 'app-medical-record',
  templateUrl: './medical-record.component.html',
  styleUrl: './medical-record.component.css'
})
export class MedicalRecordComponent {

  private _medicalRecord: MedicalRecord | null = null;
  private _activeTab: string = 'patientInformation';
  private _patientBSN!: number;
  public errorMessage: string = "";

  constructor(private medicalRecordService: MedicalrecordService,
    private loginService: LoginService
  ) { }

  ngOnInit(): void {
    this.checkSessionAndLoadMedicalRecord();
  }

  get medicalRecord(): MedicalRecord | null {
    return this._medicalRecord;
  }

  get activeTab(): string {
    return this._activeTab;
  }

  set activeTab(tab: string) {
    this._activeTab = tab;
  }

  checkSessionAndLoadMedicalRecord() {
    this.loginService.checkSession().subscribe(isLoggedIn => {
      if (isLoggedIn) {
        this.loginService.getLoggedInUser().subscribe((user: { bsn: number; patientName: string }) => {
          this._patientBSN = user.bsn;
          this.loadMedicalRecord(this._patientBSN);
        });
      } else {
        console.error('User is not logged in');
      }
    });
  }

  loadMedicalRecord(_patientBSN: number) {
    this.medicalRecordService.getMedicalRecordByPatientBSN(_patientBSN)
      .pipe(
        catchError((error) => {
          if (error.status === 404) {
            this.errorMessage = 'U heeft nog geen medisch dossier';
          } else {
            this.errorMessage = 'Er is een fout opgetreden bij het ophalen van het medisch dossier';
          }
          return of(null);
        })
      )
      .subscribe((data: MedicalRecord | null) => {
        this._medicalRecord = data;
      });
  }

  isActiveTab(tab: string): boolean {
    return this._activeTab === tab;
  }
}