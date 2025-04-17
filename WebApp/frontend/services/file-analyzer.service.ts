

import { Injectable } from '@angular/core';
import { FileAnalyzerController } from './file-analyzer.controller';
import { File } from './file.model';

@Injectable({
  providedIn: 'root'
})
export class FileAnalyzerService {

  constructor(private fileAnalyzerController: FileAnalyzerController) { }

  analyzeFileContent(file: File): Promise<any> {
    if (!file) {
      throw new Error('File is null or undefined');
    }
    return this.fileAnalyzerController.AnalyzeFileContent(file)
      .then((response: any) => {
        return response.json();
      })
      .catch((error: any) => {
        throw error;
      });
  }

}