

import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-importable-elements',
  template: `
    <input type="text" [(ngModel)]="filePath" placeholder="Enter file path">
    <ul *ngIf="importableElements">
      <li *ngFor="let element of importableElements">{{ element.name }} ({{ element.type }})</li>
    </ul>
    <div *ngIf="!importableElements && filePath">No importable elements found for the given file path.</div>
    <div *ngIf="error">{{ error }}</div>
  `
})
export class ImportableElementsComponent implements OnInit {
  filePath: string;
  importableElements: { name: string, type: string }[];
  error: string;

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
  }

  getImportableElements(): void {
    if (!this.filePath) {
      this.error = 'Please enter a file path.';
      return;
    }

    this.http.get(`https://example.com/api/GetImportableElements?filePath=${this.filePath}`)
      .subscribe(response => {
        this.importableElements = response;
        this.error = null;
      }, error => {
        this.error = 'An error occurred while retrieving importable elements.';
        console.error(error);
      });
  }

  onChange(): void {
    this.getImportableElements();
  }
}