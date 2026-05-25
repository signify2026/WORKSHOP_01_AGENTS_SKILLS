import { Injectable, inject, signal, computed } from '@angular/core';
import { Cart, CartSession, AddToCartRequest, UpdateCartItemRequest } from '../models/cart.model';
import { CartService } from './cart.service';

const CART_SESSION_KEY = 'lumina-cart-session';

@Injectable({
  providedIn: 'root'
})
export class CartStateService {
  private readonly cartService = inject(CartService);

  // State signals
  readonly cart = signal<Cart | null>(null);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  // Computed signals
  readonly itemCount = computed(() => this.cart()?.itemCount ?? 0);
  readonly isEmpty = computed(() => this.itemCount() === 0);
  readonly total = computed(() => this.cart()?.total ?? 0);
  readonly subtotal = computed(() => this.cart()?.subtotal ?? 0);
  readonly tax = computed(() => this.cart()?.tax ?? 0);
  readonly items = computed(() => this.cart()?.items ?? []);

  constructor() {
    this.loadCart();
  }

  private getOrCreateCartId(): string {
    const stored = sessionStorage.getItem(CART_SESSION_KEY);
    if (stored) {
      const session: CartSession = JSON.parse(stored);
      return session.cartId;
    }

    const newSession: CartSession = {
      cartId: crypto.randomUUID(),
      createdAt: new Date().toISOString()
    };
    sessionStorage.setItem(CART_SESSION_KEY, JSON.stringify(newSession));
    return newSession.cartId;
  }

  loadCart(): void {
    const cartId = this.getOrCreateCartId();
    this.loading.set(true);
    this.error.set(null);

    this.cartService.getCart(cartId).subscribe({
      next: (cart) => {
        this.cart.set(cart);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.error || 'Failed to load cart');
        this.loading.set(false);
      }
    });
  }

  addItem(productId: number, quantity = 1): void {
    const cartId = this.getOrCreateCartId();
    const request: AddToCartRequest = { productId, quantity };

    this.loading.set(true);
    this.error.set(null);

    this.cartService.addItem(cartId, request).subscribe({
      next: (cart) => {
        this.cart.set(cart);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.error || 'Failed to add item');
        this.loading.set(false);
      }
    });
  }

  updateQuantity(productId: number, quantity: number): void {
    const cartId = this.getOrCreateCartId();
    const request: UpdateCartItemRequest = { quantity };

    this.loading.set(true);
    this.error.set(null);

    this.cartService.updateItem(cartId, productId, request).subscribe({
      next: (cart) => {
        this.cart.set(cart);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.error || 'Failed to update quantity');
        this.loading.set(false);
      }
    });
  }

  removeItem(productId: number): void {
    const cartId = this.getOrCreateCartId();

    this.loading.set(true);
    this.error.set(null);

    this.cartService.removeItem(cartId, productId).subscribe({
      next: (cart) => {
        this.cart.set(cart);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.error || 'Failed to remove item');
        this.loading.set(false);
      }
    });
  }

  clearCart(): void {
    const cartId = this.getOrCreateCartId();

    this.loading.set(true);
    this.error.set(null);

    this.cartService.clearCart(cartId).subscribe({
      next: () => {
        this.cart.set({
          id: cartId,
          items: [],
          subtotal: 0,
          tax: 0,
          total: 0,
          itemCount: 0
        });
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set(err.error?.error || 'Failed to clear cart');
        this.loading.set(false);
      }
    });
  }
}
