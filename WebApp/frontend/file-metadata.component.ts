

```typescript
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface FileMetadata {
  fileType: string;
  language: string;
  importableElements: string[];
}

@Component({
  selector: 'app-file-metadata',
  template: `
    <div *ngIf="loading">
      <p>Loading...</p>
    </div>
    <div *ngIf="!loading && fileMetadata">
      <p>File Type: {{ fileMetadata.fileType }}</p>
      <p>Language: {{ fileMetadata.language }}</p>
      <p>Importable Elements: {{ fileMetadata.importableElements.join(', ') }}</p>
    </div>
    <div *ngIf="!loading && !fileMetadata">
      <p>No metadata available.</p>
    </div>
    <div *ngIf="error">
      <p>Error: {{ error }}</p>
    </div>
  `
})
export class FileMetadataComponent implements OnInit {
  fileMetadata: FileMetadata;
  loading = false;
  error: string;

  constructor(private http: HttpClient) { }

  ngOnInit(): void {
    this.getFileMetadata('path/to/file');
  }

  getFileMetadata(filePath: string): void {
    if (!filePath) {
      this.error = 'File path is required.';
      return;
    }

    this.loading = true;
    this.error = null;

    this.http.get(`https://example.com/api/file-metadata`, { params: { filePath } })
      .subscribe((response: FileMetadata) => {
        this.fileMetadata = response;
        this.loading = false;
      }, (error) => {
        this.error = error.message;
        this.loading = false;
      });
  }
}
```