import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Product, ProductListItem, ProductFilter, PaginatedResult } from '../models/product.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/products`;

  getProducts(filter?: ProductFilter): Observable<PaginatedResult<ProductListItem>> {
    let params = new HttpParams();
    
    if (filter) {
      if (filter.searchTerm) params = params.set('search', filter.searchTerm);
      if (filter.categoryId) params = params.set('categoryId', filter.categoryId.toString());
      if (filter.minPrice) params = params.set('minPrice', filter.minPrice.toString());
      if (filter.maxPrice) params = params.set('maxPrice', filter.maxPrice.toString());
      if (filter.minBrightness) params = params.set('minBrightness', filter.minBrightness.toString());
      if (filter.maxBrightness) params = params.set('maxBrightness', filter.maxBrightness.toString());
      if (filter.page) params = params.set('page', filter.page.toString());
      if (filter.pageSize) params = params.set('pageSize', filter.pageSize.toString());
    }

    return this.http.get<PaginatedResult<ProductListItem>>(this.apiUrl, { params });
  }

  getProductById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.apiUrl}/${id}`);
  }

  searchProducts(query: string): Observable<ProductListItem[]> {
    return this.http.get<ProductListItem[]>(`${this.apiUrl}/search`, {
      params: new HttpParams().set('q', query)
    });
  }
}
