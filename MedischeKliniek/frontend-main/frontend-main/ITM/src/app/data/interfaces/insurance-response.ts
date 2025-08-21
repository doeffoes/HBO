export interface IHealthInsurancePolicyResponse {
  BSN: number;
  policy_number: string;
  provider_name: string;
  coverage_description: string;
  start_date: string;
  end_date: string;
  first_name: string;
  middle_names?: string;
  last_name: string;
}
