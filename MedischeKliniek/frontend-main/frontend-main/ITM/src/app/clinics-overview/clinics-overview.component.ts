import { Component, Input } from '@angular/core';
import { Clinic } from '../data/interfaces/clinic';

@Component({
  selector: 'app-overview-card',
  standalone: false,
  templateUrl: './clinics-overview.component.html',
  styleUrls: ['./clinics-overview.component.css'],
})
export class ClinicOverviewComponent {
  @Input() clinic!: Clinic;
}
