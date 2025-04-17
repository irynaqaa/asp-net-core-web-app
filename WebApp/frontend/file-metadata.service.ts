

import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';

interface FileMetadata {
  name: string;
  size: number;
  type: string;
  lastModified: Date;
}

@Injectable({
  providedIn: 'root'
})
export class FileMetadataService {

  private apiUrl = 'https://api.example.com'; // Replace with actual API URL

  constructor(private http: HttpClient) { }

  getFileMetadata(filePath: string): Observable<FileMetadata> {
    if (!filePath) {
      return throwError('File path is required');
    }

    const url = `${this.apiUrl}/GetFileMetadata?filePath=${filePath}`;
    return this.http.get<FileMetadata>(url).pipe(
      map(response => response),
      catchError(this.handleError)
    );
  }

  private handleError(error: HttpErrorResponse) {
    if (error.error instanceof ErrorEvent) {
      console.error('An error occurred:', error.error.message);
    } else {
      console.error(`Backend returned code ${error.status}, body was: ${error.error}`);
    }
    return throwError('Something bad happened; please try again later.');
  }

}