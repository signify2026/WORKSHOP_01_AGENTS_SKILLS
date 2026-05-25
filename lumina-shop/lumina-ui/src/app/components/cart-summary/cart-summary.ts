import { Component, input, ChangeDetectionStrategy } from '@angular/core';
import { CurrencyPipe } from '@angular/common';

@Component({
  selector: 'app-cart-summary',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './cart-summary.html',
  styleUrl: './cart-summary.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CartSummaryComponent {
  readonly subtotal = input.required<number>();
  readonly tax = input.required<number>();
  readonly total = input.required<number>();
  readonly itemCount = input.required<number>();
}
