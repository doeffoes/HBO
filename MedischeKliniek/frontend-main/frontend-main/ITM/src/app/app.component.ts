import { Component } from '@angular/core';
import { Router } from '@angular/router'

@Component({
  selector: 'app-root',
  standalone: false,
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent {
  title = 'ITM';

  constructor (private router: Router) {}

  public isHomePage(): boolean {
    return window.location.pathname === '/';
  }

  public isLoginPage(): boolean {
    return this.router.url === '/login'
  }

  public isSignupPage(): boolean {
    return this.router.url === '/signup'
  }
}
