import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './guards/auth.guard';

import { patientClinicpanelComponent } from './patientClinic-panel/patient-clinic-panel.component';
import { CreateReviewComponent } from './create-review/create-review.component';
import { DetailClinicComponent } from './detail-clinic/detail-clinic.component';
import { PatientProfessionalsComponent } from './patient-professionals/patient-professionals.component';
import { PersonalDataComponent } from './personal-data/personal-data.component';
import { OverviewComponent } from './overview/overview.component';
import { MedicationPageComponent } from './medication-page/medication-page.component';
import { ReviewOverviewComponent } from './review-overview/review-overview.component';
import { LoginComponent } from './login/login.component';
import { SignupComponent } from './signup/signup.component';
import { MedicalRecordComponent } from './medical-record/medical-record.component';
import { InsurancePageComponent } from './insurance-page/insurance-page.component';

const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'signup', component: SignupComponent },
  { path: 'overview', component: OverviewComponent, canActivate: [AuthGuard] },
  {
    path: 'dashbaord/insurance',
    component: InsurancePageComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'reviews',
    component: CreateReviewComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'personal-data',
    component: PersonalDataComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'dashboard/medication',
    component: MedicationPageComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'clinics',
    component: patientClinicpanelComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'review-overview',
    component: ReviewOverviewComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'clinic/:id',
    component: DetailClinicComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'medicalrecord',
    component: MedicalRecordComponent,
    canActivate: [AuthGuard],
  },
  {
    path: 'professionals',
    component: PatientProfessionalsComponent,
    canActivate: [AuthGuard],
  },
  { path: '**', redirectTo: '/login' },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}
