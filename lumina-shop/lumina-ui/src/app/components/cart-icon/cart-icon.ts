import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CartStateService } from '../../services/cart-state.service';

@Component({
  selector: 'app-cart-icon',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './cart-icon.html',
  styleUrl: './cart-icon.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CartIconComponent {
  protected readonly cartState = inject(CartStateService);
}
