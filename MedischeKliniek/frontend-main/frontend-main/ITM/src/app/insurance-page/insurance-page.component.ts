import { Component, OnInit } from '@angular/core';
import { InsuranceService } from '../service/insurance-service/insurance.service';
import { HealthInsurancePolicyModel } from '../../model/insuranceModel';

@Component({
  selector: 'app-insurance-page',
  templateUrl: './insurance-page.component.html',
  styleUrl: './insurance-page.component.css',
})
export class InsurancePageComponent implements OnInit {
  private _healthInsurancePolicyModel: HealthInsurancePolicyModel | undefined =
    undefined;

  public get healthInsurancePolicyModel():
    | HealthInsurancePolicyModel
    | undefined {
    return this._healthInsurancePolicyModel;
  }
  public set healthInsurancePolicyModel(value: HealthInsurancePolicyModel) {
    this._healthInsurancePolicyModel = value;
  }

  constructor(private InsuranceService: InsuranceService) {}

  public ngOnInit(): void {
    this.InsuranceService.getInsuranceInformation().subscribe({
      next: (iHealthInsurancePolicyResponse) => {
        if (iHealthInsurancePolicyResponse) {
          this.healthInsurancePolicyModel = new HealthInsurancePolicyModel(
            iHealthInsurancePolicyResponse
          );
        }
      },
      error: (error) => {
        if (error.status === 500 || error.status === 404) {
          this._healthInsurancePolicyModel = undefined;
        } else {
          console.error(error);
        }
      },
    });
  }
}
