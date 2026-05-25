import { Component, input, output, signal, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CategoryListItem } from '../../models/category.model';
import { ProductFilter } from '../../models/product.model';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-filter-panel',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <aside class="filter-panel">
      <h2>Filters</h2>
      
      <div class="filter-section">
        <label>Search</label>
        <input 
          type="text" 
          [(ngModel)]="searchTerm"
          placeholder="Search products..."
          (input)="onFilterChange()">
      </div>

      <div class="filter-section">
        <label>Category</label>
        <select [(ngModel)]="selectedCategory" (change)="onFilterChange()">
          <option [ngValue]="null">All Categories</option>
          @for (category of categories(); track category.id) {
            <option [ngValue]="category.id">
              {{ category.name }} ({{ category.productCount }})
            </option>
          }
        </select>
      </div>

      <div class="filter-section">
        <label>Price Range</label>
        <div class="range-inputs">
          <input 
            type="number" 
            [(ngModel)]="minPrice" 
            placeholder="Min"
            (input)="onFilterChange()">
          <span>to</span>
          <input 
            type="number" 
            [(ngModel)]="maxPrice" 
            placeholder="Max"
            (input)="onFilterChange()">
        </div>
      </div>

      <div class="filter-section">
        <label>Brightness (lumens)</label>
        <div class="range-inputs">
          <input 
            type="number" 
            [(ngModel)]="minBrightness" 
            placeholder="Min"
            (input)="onFilterChange()">
          <span>to</span>
          <input 
            type="number" 
            [(ngModel)]="maxBrightness" 
            placeholder="Max"
            (input)="onFilterChange()">
        </div>
      </div>

      <button class="clear-btn" (click)="clearFilters()">Clear Filters</button>
    </aside>
  `,
  styles: [`
    .filter-panel {
      background: #fff;
      border-radius: 12px;
      padding: 24px;
      box-shadow: 0 2px 8px rgba(0,0,0,0.1);
    }
    h2 {
      font-size: 20px;
      margin-bottom: 20px;
      color: #333;
    }
    .filter-section {
      margin-bottom: 20px;
    }
    label {
      display: block;
      font-size: 14px;
      font-weight: 600;
      color: #555;
      margin-bottom: 8px;
    }
    input, select {
      width: 100%;
      padding: 10px 12px;
      border: 1px solid #ddd;
      border-radius: 8px;
      font-size: 14px;
      transition: border-color 0.2s;
    }
    input:focus, select:focus {
      outline: none;
      border-color: #2a5298;
    }
    .range-inputs {
      display: flex;
      align-items: center;
      gap: 8px;
    }
    .range-inputs input {
      flex: 1;
    }
    .range-inputs span {
      color: #888;
    }
    .clear-btn {
      width: 100%;
      padding: 12px;
      background: #f5f5f5;
      border: none;
      border-radius: 8px;
      font-size: 14px;
      font-weight: 600;
      color: #666;
      cursor: pointer;
      transition: background 0.2s;
    }
    .clear-btn:hover {
      background: #e0e0e0;
    }
  `]
})
export class FilterPanelComponent implements OnInit {
  private readonly categoryService = inject(CategoryService);
  
  filterChange = output<ProductFilter>();
  
  categories = signal<CategoryListItem[]>([]);
  
  searchTerm = '';
  selectedCategory: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;
  minBrightness: number | null = null;
  maxBrightness: number | null = null;

  ngOnInit() {
    this.loadCategories();
  }

  private loadCategories() {
    this.categoryService.getCategories().subscribe(categories => {
      this.categories.set(categories);
    });
  }

  onFilterChange() {
    const filter: ProductFilter = {};
    
    if (this.searchTerm) filter.searchTerm = this.searchTerm;
    if (this.selectedCategory) filter.categoryId = this.selectedCategory;
    if (this.minPrice) filter.minPrice = this.minPrice;
    if (this.maxPrice) filter.maxPrice = this.maxPrice;
    if (this.minBrightness) filter.minBrightness = this.minBrightness;
    if (this.maxBrightness) filter.maxBrightness = this.maxBrightness;
    
    this.filterChange.emit(filter);
  }

  clearFilters() {
    this.searchTerm = '';
    this.selectedCategory = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.minBrightness = null;
    this.maxBrightness = null;
    this.filterChange.emit({});
  }
}
