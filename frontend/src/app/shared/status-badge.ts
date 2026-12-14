import { Component, input } from '@angular/core';
import { ApplicationStatus } from '../core/models';

// A small coloured label like  [Interview]
@Component({
  selector: 'app-status-badge',
  template: `<span [class]="'badge badge-' + status().toLowerCase()">{{ status() }}</span>`,
})
export class StatusBadge {
  readonly status = input.required<ApplicationStatus>();
}
