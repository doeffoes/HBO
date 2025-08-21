import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { PersonalDataComponent } from './personal-data.component';

describe('PersonalDataComponent', () => {
  let component: PersonalDataComponent;
  let fixture: ComponentFixture<PersonalDataComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [PersonalDataComponent]
    }).compileComponents();

    fixture = TestBed.createComponent(PersonalDataComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should display correct data in name and age fields', () => {
    // Check if age and name tested correctly
    const nameInput = fixture.debugElement.query(By.css('#personalName')).nativeElement;
    const ageInput = fixture.debugElement.query(By.css('#age')).nativeElement;

    // Expects values from the component
    expect(nameInput.value).toBe('Karel ankerwout');
    expect(ageInput.value).toBe('22');
  });

  // Retrieves the input fields for address and phone number by selecting their IDs
  it('should display correct address and phone number', () => {
    const addressInput = fixture.debugElement.query(By.css('#address')).nativeElement;
    const phoneInput = fixture.debugElement.query(By.css('#phoneNumber')).nativeElement;

    // Expects a value for Phone number & adress
    expect(addressInput.value).toBe('Kaatsheuvel 1, 2283 XY');
    expect(phoneInput.value).toBe('0692106827');
  });
});
