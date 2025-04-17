

import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { LoggerService } from './logger.service';

@Injectable({
  providedIn: 'root'
})
export class TType1InstanceService {

  private apiUrl = 'https://api.example.com/CreateTType1Instance';

  constructor(private http: HttpClient, private logger: LoggerService) { }

  createTType1Instance(data: any): Observable<any> {
    if (!data || typeof data !== 'object') {
      this.logger.error('Invalid input data');
      return throwError('Invalid input data');
    }

    const headers = new HttpHeaders({
      'Content-Type': 'application/json'
    });

    return this.http.post(this.apiUrl, data, { headers })
      .pipe(
        map((response: any) => {
          if (response && response.status === 201) {
            return response.body;
          } else {
            this.logger.error('Invalid response from API');
            return throwError('Invalid response from API');
          }
        }),
        catchError((error: HttpErrorResponse) => {
          this.logger.error('Error creating TType1 instance', error);
          return throwError(error);
        })
      );
  }

}