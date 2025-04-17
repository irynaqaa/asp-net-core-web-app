

import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { LoggerService } from '../logger.service';

@Injectable({
  providedIn: 'root'
})
export class Type2Service {

  private apiUrl = 'https://api.example.com/type2';

  constructor(private http: HttpClient, private logger: LoggerService) { }

  getData(): Observable<any> {
    return this.http.get(this.apiUrl)
      .pipe(
        map((response: any) => response),
        catchError(this.handleError)
      );
  }

  postData(data: any): Observable<any> {
    if (!data || Object.keys(data).length === 0) {
      this.logger.error('Invalid data');
      return throwError('Invalid data');
    }
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    return this.http.post(this.apiUrl, data, { headers })
      .pipe(
        map((response: any) => response),
        catchError(this.handleError)
      );
  }

  putData(id: number, data: any): Observable<any> {
    if (!data || Object.keys(data).length === 0) {
      this.logger.error('Invalid data');
      return throwError('Invalid data');
    }
    const headers = new HttpHeaders({ 'Content-Type': 'application/json' });
    return this.http.put(`${this.apiUrl}/${id}`, data, { headers })
      .pipe(
        map((response: any) => response),
        catchError(this.handleError)
      );
  }

  deleteData(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`)
      .pipe(
        map((response: any) => response),
        catchError(this.handleError)
      );
  }

  private handleError(error: any) {
    this.logger.error(error);
    return throwError(error);
  }

}