import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProductService } from '../../services/product.service';
import { Product } from '../../models/product.model';
import { CartStateService } from '../../services/cart-state.service';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, CurrencyPipe],
  template: `
    <div class="product-detail-page">
      <a routerLink="/" class="back-link">← Back to Catalog</a>

      @if (loading()) {
        <div class="loading">Loading product details...</div>
      } @else if (error()) {
        <div class="error">
          <p>{{ error() }}</p>
          <a routerLink="/" class="btn">Back to Catalog</a>
        </div>
      } @else if (product()) {
        <div class="product-container">
          <div class="product-image">
            <img [src]="product()!.imageUrl || 'https://images.unsplash.com/photo-1565814329452-e1efa11c5b89?w=600&h=600&fit=crop'" [alt]="product()!.name">
          </div>

          <div class="product-info">
            <span class="category">{{ product()!.categoryName }}</span>
            <h1 class="name">{{ product()!.name }}</h1>
            
            <div class="price-stock">
              <span class="price">{{ product()!.price | currency }}</span>
              @if (product()!.stock > 0) {
                <span class="stock in-stock">✓ In Stock ({{ product()!.stock }} available)</span>
              } @else {
                <span class="stock out-of-stock">✗ Out of Stock</span>
              }
            </div>

            <p class="description">{{ product()!.description }}</p>

            <div class="specs">
              <h2>Specifications</h2>
              <div class="spec-grid">
                <div class="spec-item">
                  <span class="spec-label">Brightness</span>
                  <span class="spec-value">{{ product()!.brightness }} lumens</span>
                </div>
                <div class="spec-item">
                  <span class="spec-label">Wattage</span>
                  <span class="spec-value">{{ product()!.wattage }}W</span>
                </div>
                <div class="spec-item">
                  <span class="spec-label">Color Temperature</span>
                  <span class="spec-value">{{ product()!.colorTemperature }}K</span>
                </div>
              </div>
            </div>

            @if (product()!.stock > 0) {
              <button class="add-to-cart-btn" (click)="addToCart()" [disabled]="cartState.loading()">
                {{ cartState.loading() ? 'Adding...' : 'Add to Cart' }}
              </button>
            }
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .product-detail-page {
      padding: 24px;
      max-width: 1200px;
      margin: 0 auto;
    }
    .back-link {
      display: inline-block;
      color: #2a5298;
      text-decoration: none;
      font-weight: 500;
      margin-bottom: 24px;
    }
    .back-link:hover {
      text-decoration: underline;
    }
    .loading, .error {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      min-height: 400px;
      text-align: center;
      color: #666;
    }
    .btn {
      margin-top: 16px;
      padding: 10px 20px;
      background: #2a5298;
      color: white;
      text-decoration: none;
      border-radius: 6px;
    }
    .product-container {
      display: grid;
      grid-template-columns: 1fr 1fr;
      gap: 48px;
    }
    .product-image {
      background: #f5f5f5;
      border-radius: 12px;
      overflow: hidden;
    }
    .product-image img {
      width: 100%;
      height: auto;
      display: block;
    }
    .category {
      font-size: 14px;
      color: #2a5298;
      text-transform: uppercase;
      letter-spacing: 0.5px;
    }
    .name {
      font-size: 32px;
      font-weight: 700;
      color: #333;
      margin: 12px 0 16px;
    }
    .price-stock {
      display: flex;
      align-items: center;
      gap: 24px;
      margin-bottom: 24px;
    }
    .price {
      font-size: 28px;
      font-weight: 700;
      color: #2a5298;
    }
    .stock {
      font-size: 14px;
      font-weight: 600;
    }
    .in-stock {
      color: #2e7d32;
    }
    .out-of-stock {
      color: #d32f2f;
    }
    .description {
      font-size: 16px;
      line-height: 1.6;
      color: #555;
      margin-bottom: 32px;
    }
    .specs {
      background: #f9f9f9;
      border-radius: 12px;
      padding: 24px;
      margin-bottom: 32px;
    }
    .specs h2 {
      font-size: 18px;
      margin-bottom: 16px;
      color: #333;
    }
    .spec-grid {
      display: grid;
      grid-template-columns: repeat(3, 1fr);
      gap: 16px;
    }
    .spec-item {
      text-align: center;
    }
    .spec-label {
      display: block;
      font-size: 12px;
      color: #888;
      margin-bottom: 4px;
    }
    .spec-value {
      font-size: 18px;
      font-weight: 600;
      color: #333;
    }
    .add-to-cart-btn {
      width: 100%;
      padding: 16px;
      background: #2a5298;
      color: white;
      border: none;
      border-radius: 8px;
      font-size: 18px;
      font-weight: 600;
      cursor: pointer;
      transition: background 0.2s;
    }
    .add-to-cart-btn:hover {
      background: #1e3c72;
    }
    @media (max-width: 768px) {
      .product-container {
        grid-template-columns: 1fr;
      }
      .spec-grid {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class ProductDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly productService = inject(ProductService);
  protected readonly cartState = inject(CartStateService);

  product = signal<Product | null>(null);
  loading = signal(false);
  error = signal<string | null>(null);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) {
      this.loadProduct(id);
    } else {
      this.error.set('Invalid product ID');
    }
  }

  addToCart(): void {
    const p = this.product();
    if (p) {
      this.cartState.addItem(p.id);
    }
  }

  private loadProduct(id: number) {
    this.loading.set(true);
    this.error.set(null);

    this.productService.getProductById(id).subscribe({
      next: (product) => {
        this.product.set(product);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Product not found');
        this.loading.set(false);
        console.error('Error loading product:', err);
      }
    });
  }
}
