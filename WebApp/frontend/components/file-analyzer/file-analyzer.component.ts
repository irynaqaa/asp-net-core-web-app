

```typescript
import { Component, OnInit } from '@angular/core';
import { FileAnalyzerController } from './file-analyzer.controller';
import { File } from '@angular/file-types';

@Component({
  selector: 'app-file-analyzer',
  templateUrl: './file-analyzer.component.html',
  styleUrls: ['./file-analyzer.component.css']
})
export class FileAnalyzerComponent implements OnInit {
  fileContent: any;

  constructor(private fileAnalyzerController: FileAnalyzerController) { }

  ngOnInit(): void {
  }

  analyzeFileContent(file: File): void {
    if (file) {
      this.fileAnalyzerController.AnalyzeFileContent(file).subscribe((data: any) => {
        this.fileContent = data;
      });
    } else {
      console.error('File is required for analysis');
    }
  }
}
```