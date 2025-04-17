

import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, tap } from 'rxjs/operators';
import { TType2 } from './t-type-2.model';
import { LoggerService } from './logger.service';

@Injectable({
  providedIn: 'root'
})
export class TType2Service {

  private apiUrl = 'https://example.com/api/CreateTType2Instance';
  private httpOptions = {
    headers: new HttpHeaders({
      'Content-Type': 'application/json'
    })
  };

  constructor(private http: HttpClient, private logger: LoggerService) { }

  createTType2Instance(tType2: TType2): Observable<TType2> {
    return this.http.post<TType2>(this.apiUrl, tType2, this.httpOptions)
      .pipe(
        tap((response: TType2) => this.logger.log(`Created TType2 instance with id ${response.id}`)),
        catchError(this.handleError)
      );
  }

  private handleError(error: HttpErrorResponse) {
    if (error.error instanceof ErrorEvent) {
      this.logger.error(`An error occurred: ${error.error.message}`);
    } else {
      this.logger.error(`Backend returned code ${error.status}, body was: ${error.error}`);
    }
    return throwError(error);
  }

}