import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SiteFooter } from './layout/site-footer';
import { SiteHeader } from './layout/site-header';
import { CartToast } from './layout/cart-toast';
import { MobileCartBar } from './layout/mobile-cart-bar';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, SiteHeader, SiteFooter, MobileCartBar, CartToast],
  templateUrl: './app.html',
})
export class App {}
