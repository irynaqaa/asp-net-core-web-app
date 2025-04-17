

import { Component } from '@angular/core';

@Component({
  selector: 'app-type2',
  template: `
    <div>
      <h1>Type 2 Component</h1>
      <p>Binding: {{ data }}</p>
    </div>
  `,
  styles: []
})
export class Type2Component {
  data = 'Hello from Type 2 Component';
}