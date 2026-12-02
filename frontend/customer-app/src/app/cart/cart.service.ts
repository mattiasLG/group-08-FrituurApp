import { DOCUMENT, Injectable, computed, effect, inject, signal } from '@angular/core';
import { PRODUCTS, Product, ProductCategory } from '../menu/products';
import { BURGER_OPTIONS } from '../menu/burger-options';

export type PortionSize = 'small' | 'medium' | 'large';
export const PORTIONS: readonly { id: PortionSize; extraCents: number }[] = [
  { id: 'small', extraCents: 0 },
  { id: 'medium', extraCents: 130 },
  { id: 'large', extraCents: 260 },
];

const TAKEAWAY_VAT_RATES: Record<ProductCategory, number> = {
  fries: 6,
  snacks: 6,
  burgers: 6,
  sauces: 6,
  drinks: 6,
  alcohol: 21
};
interface StoredCartLine {
  key: string;
  productId: string;
  portion: PortionSize | null;
  quantity: number;
  removedIngredients: string[];
}
const STORAGE_KEY = 'dorve-cart';
/** Last addition, used for the short confirmation (toast). */
export interface CartAddition {
  /** Changes on every addition, so the same product twice still shows a new toast. */
  id: number;
  product: Product;
  quantity: number;
}

/** Maximum number of one product per cart line. */
export const MAX_QUANTITY = 20;

/** Browser-only prototype basket. No payment or order is sent to the backend. */
@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly document = inject(DOCUMENT);
  private readonly stored = signal<StoredCartLine[]>(this.read());
  private readonly lastAdditionState = signal<CartAddition | null>(null);
  readonly lastAddition = this.lastAdditionState.asReadonly();
  readonly lines = computed(() =>
    this.stored().flatMap((line) => {
      const product = PRODUCTS.find((item) => item.id === line.productId);
      return product ? [{ ...line, product, unitCents: this.price(product, line.portion) }] : [];
    }),
  );
  readonly count = computed(() => this.lines().reduce((sum, line) => sum + line.quantity, 0));
  readonly totalCents = computed(() =>
    this.lines().reduce((sum, line) => sum + line.unitCents * line.quantity, 0),
  );

  readonly vatBreakdown = computed(() => {

    const totalsByRate = new Map<number, number>();

    for(const line of this.lines()) {
      const rate = TAKEAWAY_VAT_RATES[line.product.category]
      const grossCents = line.unitCents * line.quantity;

      totalsByRate.set(
        rate,
        (totalsByRate.get(rate)?? 0) + grossCents,
      );
    }

    return [...totalsByRate.entries()]
    .sort(([rateA], [rateB]) => rateA - rateB)
    .map(([rate, grossCents]) => ({
      rate,
      vatCents: Math.round((grossCents * rate) / (100 + rate),
    ),
    }));
  })

  constructor() {
    effect(() => {
      try {
        this.document.defaultView?.sessionStorage.setItem(
          STORAGE_KEY,
          JSON.stringify(this.stored()),
        );
      } catch {
        /* The basket remains usable when storage is blocked. */
      }
    });
  }

  price(product: Product, portion: PortionSize | null = null): number {
    return (
      product.priceCents +
      (product.category === 'fries'
        ? (PORTIONS.find((size) => size.id === portion)?.extraCents ?? 0)
        : 0)
    );
  }

  add(
    product: Product,
    portion: PortionSize = 'small',
    removed: readonly string[] = [],
    quantity = 1,
  ): void {
    if (!product.available || product.stock < 1) return;
    const amount = Math.max(1, Math.floor(quantity));
    const before = this.count();
    const size = product.category === 'fries' ? portion : null;
    const removedIngredients = this.normaliseIngredients(product.id, removed);
    const key = this.lineKey(product.id, size, removedIngredients);
    this.stored.update((lines) => {
      const existing = lines.find((line) => line.key === key);
      if (existing)
        return lines.map((line) =>
          line.key === key
            ? { ...line, quantity: Math.min(MAX_QUANTITY, product.stock, line.quantity + amount) }
            : line,
        );
      return [
        ...lines,
        {
          key,
          productId: product.id,
          portion: size,
          quantity: Math.min(MAX_QUANTITY, product.stock, amount),
          removedIngredients,
        },
      ];
    });
    // Only confirm what was really added (the line may already be at its maximum).
    const addedQuantity = this.count() - before;
    if (addedQuantity > 0)
      this.lastAdditionState.update((previous) => ({
        id: (previous?.id ?? 0) + 1,
        product,
        quantity: addedQuantity,
      }));
  }

  /** Hides the confirmation again (e.g. when the toast is closed). */
  clearLastAddition(): void {
    this.lastAdditionState.set(null);
  }

  changeQuantity(key: string, change: number): void {
    this.stored.update((lines) =>
      lines.flatMap((line) => {
        if (line.key !== key) return [line];
        const stock = PRODUCTS.find((product) => product.id === line.productId)?.stock ?? 0;
        const quantity = Math.min(MAX_QUANTITY, stock, line.quantity + change);
        return quantity > 0 ? [{ ...line, quantity }] : [];
      }),
    );
  }

  remove(key: string): void {
    this.stored.update((lines) => lines.filter((line) => line.key !== key));
  }

  private normaliseIngredients(productId: string, removed: readonly string[]): string[] {
    const allowed = BURGER_OPTIONS[productId] ?? [];
    return [...new Set(removed.filter((id) => allowed.some((option) => option.id === id)))].sort();
  }

  private lineKey(
    productId: string,
    portion: PortionSize | null,
    removed: readonly string[],
  ): string {
    return `${productId}:${portion ?? 'standard'}${removed.length ? ':without-' + removed.join('-') : ''}`;
  }

  private read(): StoredCartLine[] {
    try {
      const value: unknown = JSON.parse(
        this.document.defaultView?.sessionStorage.getItem(STORAGE_KEY) ?? '[]',
      );
      if (!Array.isArray(value)) return [];
      return value
        .flatMap((line) => {
          if (!line || typeof line !== 'object') return [];
          const product = PRODUCTS.find((item) => item.id === line.productId && item.available);
          if (
            !product ||
            !Number.isInteger(line.quantity) ||
            line.quantity < 1 ||
            line.quantity > MAX_QUANTITY
          )
            return [];
          const portion =
            product.category === 'fries'
              ? PORTIONS.find((size) => size.id === line.portion)?.id
              : null;
          if (product.category === 'fries' && !portion) return [];
          const removedIngredients = this.normaliseIngredients(
            product.id,
            Array.isArray(line.removedIngredients)
              ? line.removedIngredients.filter((id: unknown) => typeof id === 'string')
              : [],
          );
          return [
            {
              key: this.lineKey(product.id, portion ?? null, removedIngredients),
              productId: product.id,
              portion: portion ?? null,
              quantity: Math.min(product.stock, line.quantity),
              removedIngredients,
            },
          ];
        })
        .filter((line) => line.quantity > 0);
    } catch {
      return [];
    }
  }
}
