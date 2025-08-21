import { Component } from '@angular/core';

// PersonalData interface
export interface PersonalData {
  personalName: string;
  age: string;
  address: string;
  phoneNumber: string;
  email: string;
  primaryLanguage: string;
  dateUpdated: string;
}

@Component({
  selector: 'app-personal-data',
  standalone: false,
  templateUrl: './personal-data.component.html',
  styleUrls: ['./personal-data.component.css']
})
export class PersonalDataComponent implements PersonalData {
  public personalName: string = 'Karel ankerwout';
  public age: string = '22';
  public address: string = 'Kaatsheuvel 1, 2283 XY';
  public phoneNumber: string = '0692106827';
  public email: string = 'klaasjan@gmail.com';
  public primaryLanguage: string = 'ENG';
  public dateUpdated: string = '24-9-2024';
}
