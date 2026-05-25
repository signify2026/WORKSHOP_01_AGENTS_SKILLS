import { Component, input, output, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-quantity-selector',
  standalone: true,
  templateUrl: './quantity-selector.html',
  styleUrl: './quantity-selector.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class QuantitySelectorComponent {
  readonly quantity = input.required<number>();
  readonly min = input(1);
  readonly max = input(99);
  readonly disabled = input(false);

  readonly quantityChange = output<number>();

  decrement(): void {
    const current = this.quantity();
    if (current > this.min()) {
      this.quantityChange.emit(current - 1);
    }
  }

  increment(): void {
    const current = this.quantity();
    if (current < this.max()) {
      this.quantityChange.emit(current + 1);
    }
  }

  onInputChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    let value = parseInt(input.value, 10);

    if (isNaN(value) || value < this.min()) {
      value = this.min();
    } else if (value > this.max()) {
      value = this.max();
    }

    this.quantityChange.emit(value);
  }
}
