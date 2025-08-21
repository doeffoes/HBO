import { IHealthInsurancePolicyResponse } from '../app/data/interfaces/insurance-response';

export class HealthInsurancePolicyModel {
  private _BSN: number;
  private _policyNumber: string;
  private _providerName: string;
  private _coverageDescription: string;
  private _startDate: Date;
  private _endDate: Date;
  private _firstName: string;
  private _middleNames?: string | undefined;
  private _lastName: string;

  public get BSN(): number {
    return this._BSN;
  }
  public set BSN(value: number) {
    this._BSN = value;
  }
  public get policyNumber(): string {
    return this._policyNumber;
  }
  public set policyNumber(value: string) {
    this._policyNumber = value;
  }
  public get providerName(): string {
    return this._providerName;
  }
  public set providerName(value: string) {
    this._providerName = value;
  }
  public get coverageDescription(): string {
    return this._coverageDescription;
  }
  public set coverageDescription(value: string) {
    this._coverageDescription = value;
  }
  public get startDate(): Date {
    return this._startDate;
  }
  public set startDate(value: Date) {
    this._startDate = value;
  }
  public get endDate(): Date {
    return this._endDate;
  }
  public set endDate(value: Date) {
    this._endDate = value;
  }
  public get firstName(): string {
    return this._firstName;
  }
  public set firstName(value: string) {
    this._firstName = value;
  }
  public get middleNames(): string | undefined {
    return this._middleNames;
  }
  public set middleNames(value: string | undefined) {
    this._middleNames = value;
  }

  public get lastName(): string {
    return this._lastName;
  }
  public set lastName(value: string) {
    this._lastName = value;
  }

  constructor(data: IHealthInsurancePolicyResponse) {
    this._BSN = data.BSN;
    this._policyNumber = data.policy_number;
    this._providerName = data.provider_name;
    this._coverageDescription = data.coverage_description;
    this._startDate = new Date(data.start_date);
    this._endDate = new Date(data.end_date);
    this._firstName = data.first_name;
    this._middleNames = data.middle_names;
    this._lastName = data.last_name;
  }
}
