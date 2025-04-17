

import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-file-content',
  template: `
    <p *ngIf="fileContent">{{ fileContent }}</p>
    <p *ngIf="error">{{ error }}</p>
  `
})
export class FileContentComponent implements OnInit {
  fileContent: string;
  error: string;

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.getFileContent('path_to_your_file');
  }

  getFileContent(filePath: string): void {
    this.http.get(`GetFileContent?filePath=${filePath}`, { responseType: 'text' })
      .subscribe(response => this.fileContent = response, error => this.error = error.message);
  }
}