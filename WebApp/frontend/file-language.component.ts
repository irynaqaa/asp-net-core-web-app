

```typescript
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map } from 'rxjs/operators';
import { throwError } from 'rxjs';

@Component({
  selector: 'app-file-language',
  template: `
    <p>File Language: {{ fileLanguage }}</p>
  `
})
export class FileLanguageComponent implements OnInit {
  fileLanguage: string = '';

  constructor(private http: HttpClient, private fileLanguageService: FileLanguageService) { }

  ngOnInit(): void {
    this.fileLanguageService.getFileLanguage().subscribe(response => {
      this.fileLanguage = response;
    }, error => {
      console.error(error);
    });
  }
}

import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, map } from 'rxjs/operators';
import { throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class FileLanguageService {

  private apiUrl = 'GetFileLanguage';

  constructor(private http: HttpClient) { }

  getFileLanguage() {
    return this.http.get(this.apiUrl).pipe(
      map(response => {
        if (typeof response === 'string') {
          return response;
        } else {
          return throwError('Invalid response');
        }
      }),
      catchError(error => {
        console.error(error);
        return throwError(error);
      })
    );
  }
}
```