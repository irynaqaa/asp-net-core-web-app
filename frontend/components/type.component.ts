

import { Component, OnInit } from '@angular/core';
import { TypeService } from '../type.service';

@Component({
  selector: 'app-type',
  templateUrl: './type.component.html',
  styleUrls: ['./type.component.css']
})
export class TypeComponent implements OnInit {
  result: any;
  error: any;

  constructor(private typeService: TypeService) { }

  ngOnInit(): void {
    this.typeService.getResult().subscribe(
      data => {
        if (data && data.success) {
          this.result = data.result;
        } else {
          this.error = 'Failed to retrieve result';
        }
      },
      error => {
        this.error = 'Error retrieving result: ' + error;
      }
    );
  }
}