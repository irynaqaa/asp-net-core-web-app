

```typescript
import { Component, OnInit } from '@angular/core';
import { TType1InstanceService } from './t-type1-instance.service';
import { TType1Instance } from './t-type1-instance.model';

@Component({
  selector: 'app-t-type1-instance',
  template: `
    <div>
      <h2>TType1 Instance</h2>
      <p *ngIf="instance">Id: {{ instance.id }}</p>
      <p *ngIf="instance">Name: {{ instance.name }}</p>
      <p *ngIf="error">Error: {{ error }}</p>
    </div>
  `
})
export class TType1InstanceComponent implements OnInit {
  instance: TType1Instance | null = null;
  error: string | null = null;

  constructor(private tType1InstanceService: TType1InstanceService) { }

  ngOnInit(): void {
    this.createTType1Instance();
  }

  createTType1Instance(): void {
    this.tType1InstanceService.createTType1Instance()
      .subscribe({
        next: (instance: TType1Instance) => {
          this.instance = instance;
        },
        error: (error: any) => {
          this.error = error.message;
        }
      });
  }
}
```