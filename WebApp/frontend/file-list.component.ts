

import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-file-list',
  template: `
    <ul>
      <li *ngFor="let file of files">{{ file }}</li>
    </ul>
  `
})
export class FileListComponent implements OnInit {
  files: string[];

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.http.get<string[]>('/api/GetFiles').subscribe({
      next: (response) => {
        if (response && Array.isArray(response)) {
          this.files = response;
        } else {
          console.error('Invalid response data');
        }
      },
      error: (error) => {
        console.error('Error fetching files:', error);
      }
    });
  }
}