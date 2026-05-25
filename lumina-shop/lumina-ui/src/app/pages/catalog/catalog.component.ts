import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProductCardComponent } from '../../components/product-card/product-card.component';
import { FilterPanelComponent } from '../../components/filter-panel/filter-panel.component';
import { ProductService } from '../../services/product.service';
import { ProductListItem, ProductFilter, PaginatedResult } from '../../models/product.model';

@Component({
  selector: 'app-catalog',
  standalone: true,
  imports: [CommonModule, ProductCardComponent, FilterPanelComponent],
  template: `
    <div class="catalog-page">
      <header class="page-header">
        <h1>Lighting Products</h1>
        <p>Discover our premium collection of smart lighting solutions</p>
      </header>

      <div class="catalog-layout">
        <app-filter-panel (filterChange)="onFilterChange($event)"></app-filter-panel>
        
        <main class="products-section">
          @if (loading()) {
            <div class="loading">Loading products...</div>
          } @else if (error()) {
            <div class="error">
              <p>{{ error() }}</p>
              <button (click)="loadProducts()">Retry</button>
            </div>
          } @else {
            <div class="results-info">
              <span>Showing {{ products().length }} of {{ totalCount() }} products</span>
            </div>

            @if (products().length === 0) {
              <div class="no-results">
                <p>No products found matching your criteria.</p>
              </div>
            } @else {
              <div class="product-grid">
                @for (product of products(); track product.id) {
                  <app-product-card [product]="product"></app-product-card>
                }
              </div>

              @if (hasMore()) {
                <div class="pagination">
                  <button (click)="loadMore()" [disabled]="loading()">
                    Load More
                  </button>
                </div>
              }
            }
          }
        </main>
      </div>
    </div>
  `,
  styles: [`
    .catalog-page {
      padding: 24px;
      max-width: 1400px;
      margin: 0 auto;
    }
    .page-header {
      text-align: center;
      margin-bottom: 32px;
    }
    .page-header h1 {
      font-size: 36px;
      color: #333;
      margin-bottom: 8px;
    }
    .page-header p {
      font-size: 18px;
      color: #666;
    }
    .catalog-layout {
      display: grid;
      grid-template-columns: 280px 1fr;
      gap: 24px;
    }
    .products-section {
      min-height: 400px;
    }
    .results-info {
      margin-bottom: 16px;
      color: #666;
      font-size: 14px;
    }
    .product-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
      gap: 24px;
    }
    .loading, .error, .no-results {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      min-height: 300px;
      text-align: center;
      color: #666;
    }
    .error button {
      margin-top: 16px;
      padding: 10px 20px;
      background: #2a5298;
      color: white;
      border: none;
      border-radius: 6px;
      cursor: pointer;
    }
    .pagination {
      display: flex;
      justify-content: center;
      margin-top: 32px;
    }
    .pagination button {
      padding: 12px 32px;
      background: #2a5298;
      color: white;
      border: none;
      border-radius: 8px;
      font-size: 16px;
      cursor: pointer;
      transition: background 0.2s;
    }
    .pagination button:hover:not(:disabled) {
      background: #1e3c72;
    }
    .pagination button:disabled {
      background: #ccc;
      cursor: not-allowed;
    }
    @media (max-width: 768px) {
      .catalog-layout {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class CatalogComponent implements OnInit {
  private readonly productService = inject(ProductService);
  
  products = signal<ProductListItem[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  totalCount = signal(0);
  currentPage = signal(1);
  pageSize = 12;
  currentFilter: ProductFilter = {};

  get hasMore(): () => boolean {
    return () => this.products().length < this.totalCount();
  }

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
    this.loading.set(true);
    this.error.set(null);
    
    const filter: ProductFilter = {
      ...this.currentFilter,
      page: 1,
      pageSize: this.pageSize
    };

    this.productService.getProducts(filter).subscribe({
      next: (result) => {
        this.products.set(result.items);
        this.totalCount.set(result.totalCount);
        this.currentPage.set(1);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Failed to load products. Please try again.');
        this.loading.set(false);
        console.error('Error loading products:', err);
      }
    });
  }

  onFilterChange(filter: ProductFilter) {
    this.currentFilter = filter;
    this.loadProducts();
  }

  loadMore() {
    if (this.loading()) return;
    
    this.loading.set(true);
    const nextPage = this.currentPage() + 1;
    
    const filter: ProductFilter = {
      ...this.currentFilter,
      page: nextPage,
      pageSize: this.pageSize
    };

    this.productService.getProducts(filter).subscribe({
      next: (result) => {
        this.products.update(current => [...current, ...result.items]);
        this.currentPage.set(nextPage);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Failed to load more products.');
        this.loading.set(false);
        console.error('Error loading more products:', err);
      }
    });
  }
}
