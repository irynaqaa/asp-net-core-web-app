

import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppComponent } from './app.component';
import { FileAnalyzerComponent } from './file-analyzer/file-analyzer.component';
import { FileLanguageComponent } from './file-language/file-language.component';
import { FileMetadataComponent } from './file-metadata/file-metadata.component';
import { FileAnalyzerService } from './services/file-analyzer.service';
import { FileMetadataService } from './services/file-metadata.service';

@NgModule({
  declarations: [
    AppComponent,
    FileAnalyzerComponent,
    FileLanguageComponent,
    FileMetadataComponent
  ],
  imports: [
    BrowserModule
  ],
  providers: [
    FileAnalyzerService,
    FileMetadataService
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }