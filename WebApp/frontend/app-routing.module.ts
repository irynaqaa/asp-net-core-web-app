

```typescript
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { FileLanguageComponent } from './file-language/file-language.component';

const routes: Routes = [
  {
    path: 'file-language',
    component: FileLanguageComponent
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
```