import { Component, computed, input } from '@angular/core';

// A circular progress ring showing the match score (pure CSS, no chart library)
@Component({
  selector: 'app-score-ring',
  template: `
    <div [class]="'score-ring ' + level()" [style.--score]="value()">
      <span>{{ value() }}%</span>
    </div>
  `,
})
export class ScoreRing {
  readonly score = input<number | null>(null);

  readonly value = computed(() => this.score() ?? 0);
  readonly level = computed(() => (this.value() >= 75 ? 'high' : this.value() >= 50 ? 'medium' : 'low'));
}
