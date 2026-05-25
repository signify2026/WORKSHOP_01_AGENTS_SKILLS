import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Cart, AddToCartRequest, UpdateCartItemRequest } from '../models/cart.model';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/cart`;

  getCart(cartId: string): Observable<Cart> {
    return this.http.get<Cart>(`${this.apiUrl}/${cartId}`);
  }

  addItem(cartId: string, request: AddToCartRequest): Observable<Cart> {
    return this.http.post<Cart>(`${this.apiUrl}/${cartId}/items`, request);
  }

  updateItem(cartId: string, productId: number, request: UpdateCartItemRequest): Observable<Cart> {
    return this.http.put<Cart>(`${this.apiUrl}/${cartId}/items/${productId}`, request);
  }

  removeItem(cartId: string, productId: number): Observable<Cart> {
    return this.http.delete<Cart>(`${this.apiUrl}/${cartId}/items/${productId}`);
  }

  clearCart(cartId: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${cartId}`);
  }
}
