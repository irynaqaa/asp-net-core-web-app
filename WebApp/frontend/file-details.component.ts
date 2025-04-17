

```typescript
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';

interface FileDetails {
  fileName: string;
  fileSize: number;
  fileType: string;
}

@Component({
  selector: 'app-file-details',
  template: `
    <div *ngIf="fileDetails">
      <h2>{{ fileDetails.fileName }}</h2>
      <p>File Size: {{ fileDetails.fileSize }} bytes</p>
      <p>File Type: {{ fileDetails.fileType }}</p>
    </div>
    <div *ngIf="loading">Loading...</div>
    <div *ngIf="error">Error: {{ error }}</div>
  `
})
export class FileDetailsComponent implements OnInit {
  fileDetails: FileDetails | null = null;
  loading = false;
  error = '';

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.loading = true;
    this.getFileDetails().subscribe(
      (response: FileDetails) => {
        this.fileDetails = response;
        this.loading = false;
      },
      (error: any) => {
        this.error = error.message;
        this.loading = false;
      }
    );
  }

  getFileDetails(): Observable<FileDetails> {
    return this.http.get<FileDetails>('https://example.com/api/GetFileDetails').pipe(
      tap(() => this.loading = true),
      map((response: any) => response as FileDetails),
      catchError((error: any) => {
        this.error = error.message;
        return of(null);
      })
    );
  }
}
```