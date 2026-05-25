import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CartStateService } from '../../services/cart-state.service';
import { CartItemComponent } from '../../components/cart-item/cart-item';
import { CartSummaryComponent } from '../../components/cart-summary/cart-summary';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [RouterLink, CartItemComponent, CartSummaryComponent],
  templateUrl: './cart.html',
  styleUrl: './cart.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CartComponent {
  protected readonly cartState = inject(CartStateService);

  onQuantityChange(event: { productId: number; quantity: number }): void {
    this.cartState.updateQuantity(event.productId, event.quantity);
  }

  onRemoveItem(productId: number): void {
    this.cartState.removeItem(productId);
  }

  onClearCart(): void {
    if (confirm('Are you sure you want to clear your cart?')) {
      this.cartState.clearCart();
    }
  }
}
