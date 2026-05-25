import { Component, signal } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router';
import { CartIconComponent } from './components/cart-icon/cart-icon';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, CartIconComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  protected readonly title = signal('LuminaShop');
}
