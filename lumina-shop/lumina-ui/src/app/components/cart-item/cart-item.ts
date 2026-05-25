import { Component, input, output, ChangeDetectionStrategy } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { CartItem } from '../../models/cart.model';
import { QuantitySelectorComponent } from '../quantity-selector/quantity-selector';

@Component({
  selector: 'app-cart-item',
  standalone: true,
  imports: [CurrencyPipe, QuantitySelectorComponent],
  templateUrl: './cart-item.html',
  styleUrl: './cart-item.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CartItemComponent {
  readonly item = input.required<CartItem>();
  readonly disabled = input(false);

  readonly quantityChange = output<{ productId: number; quantity: number }>();
  readonly remove = output<number>();

  onQuantityChange(quantity: number): void {
    this.quantityChange.emit({ 
      productId: this.item().productId, 
      quantity 
    });
  }

  onRemove(): void {
    this.remove.emit(this.item().productId);
  }
}
