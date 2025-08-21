import { Component, OnInit, HostListener, Inject } from '@angular/core';
import { IMedicationResponse } from '../data/interfaces/Medicationresponse';
import { CookieService } from 'ngx-cookie-service';
import { debounceTime, Subject } from 'rxjs';
import { MedicationService } from '../service/medication-service/medication.service';

@Component({
  selector: 'app-medication-page',
  standalone: false,
  templateUrl: './medication-page.component.html',
  styleUrl: './medication-page.component.css',
})
export class MedicationPageComponent implements OnInit {
  public medications: IMedicationResponse[] = [];
  private limit: number = 4;
  private page: number = 1;
  private searchTerms: string = '';
  private searchSubject: Subject<string> = new Subject<string>();

  constructor(
    private medicationService: MedicationService,
    @Inject(CookieService) private cookieService: CookieService
  ) {}

  public getPage(): number {
    return this.page;
  }

  public setPage(page: number) {
    this.page = page;
  }
  public getLimit(): number {
    return this.limit;
  }

  public setLimit(limit: number) {
    this.limit = limit;
  }

  ngOnInit(): void {
    this.setTestCookie();
    this.loadMedications();

    this.searchSubject.pipe(debounceTime(300)).subscribe((searchText) => {
      this.searchTerms = searchText;
      this.page = 1;
      this.medications = [];
      this.loadMedications();
    });
  }

  private loadMedications(): void {
    this.medicationService
      .getMedications(this.limit, this.page, this.searchTerms)
      .subscribe({
        next: (data) => {
          this.medications.push(...data);
        },
        error: (error) => {
          console.error('Error loading medications:', error);
        },
      });
  }

  private setTestCookie(): void {
    const cookieName: string = 'sid';
    const cookieValue: string = '007';
    const expiresDate: Date = new Date();
    expiresDate.setDate(expiresDate.getDate() + 7);

    this.cookieService.set(cookieName, cookieValue, {
      expires: expiresDate,
      path: '/',
    });
  }

  public onSearchInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.searchSubject.next(input.value);
  }

  @HostListener('window:scroll', [])
  public onWindowScroll(): void {
    const windowHeight =
      'innerHeight' in window
        ? window.innerHeight
        : document.documentElement.offsetHeight;
    const body = document.body;
    const html = document.documentElement;

    const documentHeight = Math.max(
      body.scrollHeight,
      body.offsetHeight,
      html.clientHeight,
      html.scrollHeight,
      html.offsetHeight
    );

    const windowScroll =
      window.scrollY || html.scrollTop || body.scrollTop || 0;

    if (windowScroll + windowHeight >= documentHeight) {
      this.page++;
      this.loadMedications();
    }
  }
}
