

import { Component, OnInit } from '@angular/core';
import { TType2Service } from '../t-type-2.service';
import { TType2 } from '../t-type-2.model';

@Component({
  selector: 'app-t-type-2',
  template: `
    <div>
      <h1>TType2 Instance Properties</h1>
      <ul *ngIf="instance">
        <li *ngFor="let property of instance | keyvalue">{{ property.key }}: {{ property.value }}</li>
      </ul>
      <div *ngIf="loading">Loading...</div>
      <div *ngIf="error">Error: {{ error }}</div>
    </div>
  `
})
export class TType2Component implements OnInit {
  instance: TType2;
  loading: boolean;
  error: string;

  constructor(private tType2Service: TType2Service) { }

  ngOnInit(): void {
    this.loading = true;
    this.tType2Service.createTType2Instance().subscribe(
      (instance: TType2) => {
        this.instance = instance;
        this.loading = false;
      },
      (error: any) => {
        this.error = error.message;
        this.loading = false;
      }
    );
  }
}