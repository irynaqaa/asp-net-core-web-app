

import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-file-type',
  templateUrl: './file-type.component.html',
  styleUrls: ['./file-type.component.css']
})
export class FileTypeComponent implements OnInit {

  constructor(private http: HttpClient, private route: ActivatedRoute) { }

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      const filePath = params['filePath'];
      this.http.get(`/api/filetype?filePath=${filePath}`).subscribe(
        response => {
          console.log(response);
        },
        error => {
          console.error(error);
        }
      );
    });
  }

}