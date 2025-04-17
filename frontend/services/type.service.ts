

import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TypeService {

  private apiUrl: string;

  constructor(private http: HttpClient) { }

  /**
   * Calls the overridden method on the backend and returns the result as an Observable.
   * 
   * @param apiUrl The URL of the backend API.
   * @returns An Observable containing the result of the overridden method.
   */
  CallOverriddenMethod(): Observable<any> {
    return this.http.get(`${this.apiUrl}/overridden-method`)
      .pipe(
        map((response: any) => {
          if (response && response.result) {
            return response.result;
          } else {
            throw new Error('Invalid response from backend');
          }
        }),
        catchError((error: HttpErrorResponse) => {
          return throwError(error);
        })
      );
  }

  /**
   * Sets the API URL for the backend.
   * 
   * @param apiUrl The URL of the backend API.
   */
  setApiUrl(apiUrl: string): void {
    this.apiUrl = apiUrl;
  }

}