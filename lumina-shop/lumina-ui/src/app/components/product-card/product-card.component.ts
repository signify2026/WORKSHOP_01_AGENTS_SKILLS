import { Component, input, inject } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProductListItem } from '../../models/product.model';
import { CartStateService } from '../../services/cart-state.service';

@Component({
  selector: 'app-product-card',
  standalone: true,
  imports: [CommonModule, RouterLink, CurrencyPipe],
  template: `
    <div class="product-card" [class.out-of-stock]="!product().inStock">
      <div class="product-image">
        <img [src]="product().imageUrl || 'https://images.unsplash.com/photo-1565814329452-e1efa11c5b89?w=400&h=400&fit=crop'" [alt]="product().name">
        @if (!product().inStock) {
          <span class="badge out-of-stock-badge">Out of Stock</span>
        }
      </div>
      <div class="product-info">
        <span class="category">{{ product().categoryName }}</span>
        <h3 class="name">{{ product().name }}</h3>
        <div class="specs">
          <span class="brightness">💡 {{ product().brightness }} lm</span>
        </div>
        <div class="footer">
          <span class="price">{{ product().price | currency }}</span>
          <div class="actions">
            @if (product().inStock) {
              <button class="cart-btn" (click)="addToCart($event)" [disabled]="cartState.loading()" title="Add to Cart">🛒</button>
            }
            <a [routerLink]="['/products', product().id]" class="view-btn">View</a>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .product-card {
      background: #fff;
      border-radius: 12px;
      overflow: hidden;
      box-shadow: 0 2px 8px rgba(0,0,0,0.1);
      transition: transform 0.2s, box-shadow 0.2s;
    }
    .product-card:hover {
      transform: translateY(-4px);
      box-shadow: 0 8px 24px rgba(0,0,0,0.15);
    }
    .product-card.out-of-stock {
      opacity: 0.7;
    }
    .product-image {
      position: relative;
      height: 200px;
      background: #f5f5f5;
    }
    .product-image img {
      width: 100%;
      height: 100%;
      object-fit: cover;
    }
    .badge {
      position: absolute;
      top: 10px;
      right: 10px;
      padding: 4px 12px;
      border-radius: 20px;
      font-size: 12px;
      font-weight: 600;
    }
    .out-of-stock-badge {
      background: #ff4444;
      color: white;
    }
    .product-info {
      padding: 16px;
    }
    .category {
      font-size: 12px;
      color: #666;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }
    .name {
      font-size: 18px;
      font-weight: 600;
      margin: 8px 0;
      color: #333;
    }
    .specs {
      font-size: 14px;
      color: #888;
      margin-bottom: 12px;
    }
    .footer {
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
    .price {
      font-size: 20px;
      font-weight: 700;
      color: #2a5298;
    }
    .actions {
      display: flex;
      gap: 8px;
    }
    .cart-btn {
      padding: 8px 12px;
      background: #27ae60;
      border: none;
      border-radius: 6px;
      font-size: 14px;
      cursor: pointer;
      transition: background 0.2s;
    }
    .cart-btn:hover:not(:disabled) {
      background: #219a52;
    }
    .cart-btn:disabled {
      opacity: 0.5;
      cursor: not-allowed;
    }
    .view-btn {
      padding: 8px 16px;
      background: #2a5298;
      color: white;
      border-radius: 6px;
      text-decoration: none;
      font-size: 14px;
      transition: background 0.2s;
    }
    .view-btn:hover {
      background: #1e3c72;
    }
  `]
})
export class ProductCardComponent {
  protected readonly cartState = inject(CartStateService);
  
  product = input.required<ProductListItem>();

  addToCart(event: Event): void {
    event.stopPropagation();
    this.cartState.addItem(this.product().id);
  }
}
