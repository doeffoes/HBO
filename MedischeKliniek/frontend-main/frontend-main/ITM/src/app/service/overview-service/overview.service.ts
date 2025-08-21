import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class OverviewService {
  private apiUrl: string = environment.apiBaseUrl;
  public errorMessage: Error | undefined;

  public getUserOverview() {
    return fetch(`${this.apiUrl}/user/overview`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json',
      },
      credentials: 'include', // Include cookies with the request
    })
      .then((response) => {
        if (!response.ok) {
          this.errorMessage = new Error('HTTP status ' + response.status);
          return this.errorMessage;
        }
        return response.json();
      })
      .catch((error) => {
        this.errorMessage = new Error(
          'There was a problem with the fetch operation: ' + error.message
        );
        return this.errorMessage;
      });
  }
}
