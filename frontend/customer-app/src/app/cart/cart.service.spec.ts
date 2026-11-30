import { TestBed } from '@angular/core/testing';
import { CartService, MAX_QUANTITY } from './cart.service';
import { PRODUCTS } from '../menu/products';

describe('CartService', () => {
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({});
  });

  it('keeps different fries sizes separate and updates the total when quantities change', () => {
    const cart = TestBed.inject(CartService);
    const fries = PRODUCTS.find((product) => product.id === 'fries')!;
    cart.add(fries, 'small');
    cart.add(fries, 'large');
    cart.add(fries, 'large');
    expect(cart.lines().length).toBe(2);
    expect(cart.count()).toBe(3);
    expect(cart.totalCents()).toBe(1480);
    cart.changeQuantity('fries:large', -1);
    expect(cart.totalCents()).toBe(900);
    cart.remove('fries:small');
    expect(cart.lines()[0].portion).toBe('large');
    expect(cart.totalCents()).toBe(580);
  });

  it('stores and restores the chosen portion in the browser session', () => {
    const cart = TestBed.inject(CartService);
    cart.add(
      PRODUCTS.find((product) => product.id === 'julientje')!,
      'medium',
    );
    TestBed.tick();
    TestBed.resetTestingModule();
    const restored = TestBed.inject(CartService);
    expect(restored.lines()[0].product.id).toBe('julientje');
    expect(restored.lines()[0].portion).toBe('medium');
    expect(restored.totalCents()).toBe(1180);
  });

  it('keeps burgers with different omitted ingredients separate', () => {
    const cart = TestBed.inject(CartService);
    const burger = PRODUCTS.find((product) => product.id === 'burger')!;
    cart.add(burger, 'small', ['tomato']);
    cart.add(burger, 'small', ['cheese']);
    cart.add(burger, 'small', ['tomato']);
    expect(cart.lines().length).toBe(2);
    expect(cart.lines().find((line) => line.removedIngredients.includes('tomato'))?.quantity).toBe(
      2,
    );
    expect(cart.count()).toBe(3);
    expect(cart.totalCents()).toBe(2250);
  });

  it('adds a chosen quantity at once and never more than the maximum or the stock', () => {
    const cart = TestBed.inject(CartService);
    const burger = PRODUCTS.find((product) => product.id === 'burger')!;
    cart.add(burger, 'small', [], 3);
    expect(cart.count()).toBe(3);
    cart.add(burger, 'small', [], 2);
    expect(cart.lines().length).toBe(1);
    expect(cart.count()).toBe(5);
    cart.add(burger, 'small', [], 50);
    expect(cart.count()).toBe(Math.min(MAX_QUANTITY, burger.stock));
  });
});
