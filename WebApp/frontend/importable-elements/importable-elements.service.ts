

import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { LoggerService } from '../logger/logger.service';

@Injectable({
  providedIn: 'root'
})
export class ImportableElementsService {

  private apiUrl = 'https://example.com/api/GetImportableElements';

  constructor(private http: HttpClient, private loggerService: LoggerService) { }

  getImportableElements(): Observable<any> {
    return this.http.get(this.apiUrl)
      .pipe(
        map((response: any) => this.validateResponseData(response)),
        catchError((error: HttpErrorResponse) => this.handleError(error))
      );
  }

  private validateResponseData(response: any): any {
    if (!response || !response.data) {
      throw new Error('Invalid response data');
    }
    return response.data;
  }

  private handleError(error: HttpErrorResponse): Observable<never> {
    this.loggerService.error(`An error occurred: ${error.message}`);
    return throwError(error);
  }

}