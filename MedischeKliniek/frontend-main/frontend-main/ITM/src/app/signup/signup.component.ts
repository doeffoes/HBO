import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { SignupService } from '../service/signup-service/signup.service';
import { SignupData } from '../data/interfaces/signupData';

@Component({
  selector: 'app-signup',
  templateUrl: './signup.component.html',
  styleUrls: ['./signup.component.css']
})
export class SignupComponent {
  public form: FormGroup;
  public submitted = false;
  public signupError: string | null = null;

  constructor(
    private fb: FormBuilder,
    private signupService: SignupService,
    private router: Router
  ) {
    this.form = this.fb.group({
      bsn: ['', [Validators.required, Validators.min(0)]],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      userName: ['', Validators.required],
      profilePicture: [''],
      phoneNumber: ['', [Validators.required, Validators.min(0)]],
      streetName: ['', Validators.required],
      addressNumber: ['', Validators.required],
      password: ['', [Validators.required, Validators.minLength(6)]],
      city: ['', Validators.required],
      postalCode: ['', Validators.required],
      province: ['', Validators.required],
      countryOfResidence: ['', Validators.required],
      insurancePolicy: ['', Validators.required],
      userType: [0, Validators.required]
    });
  }

  get data() {
    return this.form.controls;
  }

  onSubmit() {
    this.submitted = true;
    this.signupError = null;

    if (this.form.invalid) {
      return;
    }

    const signupData: SignupData = this.form.value;

    this.signupService.registerUser(signupData).subscribe({
      next: () => {
        this.router.navigate(['/login'], { 
          state: { call: true }
        });
      },
      error: (error: unknown) => {
        this.signupError = 'Registration failed. Please try again.';
        console.error('Signup failed:', error);
      }
    });
  }
}