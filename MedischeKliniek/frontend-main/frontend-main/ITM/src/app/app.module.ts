// src/app/app.module.ts
import { CUSTOM_ELEMENTS_SCHEMA, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppComponent } from './app.component';
import { TestDetailComponent } from './test-detail/test-detail.component';
import { AppRoutingModule } from './app-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { NgxPaginationModule } from 'ngx-pagination';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

// Import other components
import { patientClinicpanelComponent } from './patientClinic-panel/patient-clinic-panel.component';
import { ClinicOverviewComponent } from './clinics-overview/clinics-overview.component';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { NavbarComponent } from './navbar/navbar.component';
import { CreateReviewComponent } from './create-review/create-review.component';
import { ReviewOverviewComponent } from './review-overview/review-overview.component';
import { DetailClinicComponent } from './detail-clinic/detail-clinic.component';
import { RouterModule } from '@angular/router';
import { PersonalDataComponent } from './personal-data/personal-data.component';
import { OverviewComponent } from './overview/overview.component';
import { PatientProfessionalsComponent } from './patient-professionals/patient-professionals.component';
import { MedicationPageComponent } from './medication-page/medication-page.component';
import { MedicalRecordComponent } from './medical-record/medical-record.component';
import { LoginComponent } from './login/login.component';
import { SignupComponent } from './signup/signup.component';
import { InsurancePageComponent } from './insurance-page/insurance-page.component';


@NgModule({
  declarations: [
    AppComponent,
    TestDetailComponent,
    patientClinicpanelComponent,
    ClinicOverviewComponent,
    NavbarComponent,
    CreateReviewComponent,
    ReviewOverviewComponent,
    DetailClinicComponent,
    PersonalDataComponent,
    OverviewComponent,
    PatientProfessionalsComponent,
    MedicationPageComponent,
    MedicalRecordComponent,
    LoginComponent,
    SignupComponent,
    InsurancePageComponent,
  ],
  imports: [
    BrowserModule,
    FontAwesomeModule,
    AppRoutingModule,
    ReactiveFormsModule,
    NgxPaginationModule,
    HttpClientModule,
    RouterModule,
    CommonModule,
    FormsModule,
  ],
  providers: [],
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
  bootstrap: [AppComponent],
})
export class AppModule { }
