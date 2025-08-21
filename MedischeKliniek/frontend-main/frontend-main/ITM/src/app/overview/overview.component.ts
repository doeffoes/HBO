import { Component, OnInit } from '@angular/core';

interface Graph {
  title: string;
  type: string;
  value?: number;
  systolic?: number;
  diastolic?: number;
  source: string;
  lastUpdated: string;
}

@Component({
  selector: 'app-overview',
  standalone: false,
  templateUrl: './overview.component.html',
  styleUrls: ['./overview.component.css']
})
export class OverviewComponent implements OnInit {
  public searchQuery: string = '';
  public graphs: Graph[] = [
    {
      title: 'BMI',
      type: 'bmi',
      value: 26,
      source: 'Gezondheidsapp',
      lastUpdated: '24-9-2024'
    }
  ];

  public ngOnInit(): void {
    // Initialization logic can be added here if needed
    console.log('OverviewComponent initialized');
  }

  public addGraph(): void {
    if(this.searchQuery.toLowerCase() === 'bloeddruk') {
      this.graphs.push({
        title: 'Bloeddruk',
        type: 'bloeddruk',
        systolic: 145,
        diastolic: 95,
        source: 'Smartwatch',
        lastUpdated: '24-9-2024'
      });
    } else if (this.searchQuery.toLowerCase() === 'bmi') {
      this.graphs.push({
        title: 'BMI',
        type: 'bmi',
        value: 26,
        source: 'Gezondheidsapp',
        lastUpdated: '24-9-2024'
      });
    } else {
      alert('Geen gegevens gevonden voor de zoekopdracht.');
    }
    this.searchQuery = ''; // Reset de zoekopdracht
  }
}