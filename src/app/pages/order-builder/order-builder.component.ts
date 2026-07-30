import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';
import { MenuService } from '../../core/services/menu.service';
import { OrderService } from '../../core/services/order.service';
import { KitchenService } from '../../core/services/kitchen.service';
import { AuthService } from '../../core/services/auth.service';
import { TableService } from '../../core/services/table.service';
import { PaymentService } from '../../core/services/payment.service';
import { Category, MenuItem, RestaurantTable, Order, PaymentMethod } from '../../core/models';

export interface CartItem {
  menuItem: MenuItem;
  quantity: number;
  notes: string;
}

@Component({
  selector: 'os-order-builder',
  templateUrl: './order-builder.component.html',
  styleUrls: ['./order-builder.component.scss'],
})
export class OrderBuilderComponent implements OnInit {
  @Input() table: RestaurantTable | null = null;
  @Output() close = new EventEmitter<void>();
  @Output() orderCreated = new EventEmitter<void>();

  guestCount = 0;
  paxInput = '';
  showPaxSelector = true;
  paxKeys = ['1','2','3','4','5','6','7','8','9','C','0','⌫'];

  categories: Category[] = [];
  menuItems: MenuItem[] = [];
  selectedCategory: number | null = null;
  cart: CartItem[] = [];
  searchQuery = '';
  activePanel: 'menu' | 'cart' = 'menu';
  showDiscardDialog = false;
  showConfirmDialog = false;
  existingOrders: Order[] = [];
  showRemoveDialog = false;
  removeTargetOrderId: number | null = null;
  removeTargetItemId: number | null = null;
  removeTargetItemName = '';

  selectedPaymentMethod: PaymentMethod = 'cash';
  processingPayment = false;
  showSettleDialog = false;

  paymentMethods: { value: PaymentMethod; icon: string; label: string }[] = [
    { value: 'cash', icon: 'payments', label: 'CASH' },
    { value: 'card', icon: 'credit_card', label: 'CARD' },
    { value: 'qr', icon: 'qr_code', label: 'QR PAY' },
    { value: 'mobile', icon: 'smartphone', label: 'MOBILE' },
  ];

  constructor(
    private menuService: MenuService,
    private orderService: OrderService,
    private kitchenService: KitchenService,
    private tableService: TableService,
    public auth: AuthService,
    private paymentService: PaymentService
  ) {}

  get canRemoveExistingItem(): boolean {
    return this.auth.hasRole('admin', 'manager', 'cashier');
  }

  ngOnInit(): void {
    this.menuService.categories$.subscribe(c => this.categories = c);
    this.menuService.menuItems$.subscribe(m => this.menuItems = m);
    if (this.table?.status === 'occupied') {
      this.guestCount = this.table.guestCount || 0;
      this.showPaxSelector = false;
      this.loadExistingOrders();
    }
  }

  loadExistingOrders(): void {
    if (!this.table) return;
    this.orderService.getOrdersByTable(this.table.id).subscribe(orders => {
      this.existingOrders = orders;
    });
  }

  get mergedExistingItems(): { name: string; quantity: number; totalPrice: number; orderId: number; itemIds: number[]; status: string; cancellationReason?: string }[] {
    const map = new Map<string, { name: string; quantity: number; totalPrice: number; orderId: number; itemIds: number[]; status: string; cancellationReason?: string }>();
    for (const order of this.existingOrders) {
      for (const item of order.items) {
        const key = item.name;
        const existing = map.get(key);
        if (existing) {
          existing.quantity += item.quantity;
          existing.totalPrice += item.totalPrice;
          existing.itemIds.push(item.id);
        } else {
          map.set(key, {
            name: item.name,
            quantity: item.quantity,
            totalPrice: item.totalPrice,
            orderId: order.id,
            itemIds: [item.id],
            status: item.status,
            cancellationReason: item.cancellationReason,
          });
        }
      }
    }
    return Array.from(map.values());
  }

  get existingTotal(): number {
    return this.existingOrders.reduce((sum, o) => sum + o.total, 0);
  }

  removeExistingItem(orderId: number, itemId: number, itemName: string): void {
    this.removeTargetOrderId = orderId;
    this.removeTargetItemId = itemId;
    this.removeTargetItemName = itemName;
    this.showRemoveDialog = true;
  }

  confirmRemoveItem(reason: string): void {
    if (this.removeTargetOrderId == null || this.removeTargetItemId == null) return;
    this.orderService.removeOrderItem(this.removeTargetOrderId, this.removeTargetItemId, reason).subscribe(result => {
      if (result) {
        this.existingOrders = this.existingOrders.map(o =>
          o.id === this.removeTargetOrderId ? result : o
        ).filter(o => o.items.length > 0);
      }
    });
    this.showRemoveDialog = false;
    this.removeTargetOrderId = null;
    this.removeTargetItemId = null;
    this.removeTargetItemName = '';
  }

  cancelRemoveItem(): void {
    this.showRemoveDialog = false;
    this.removeTargetOrderId = null;
    this.removeTargetItemId = null;
    this.removeTargetItemName = '';
  }

  // --- PAX Keypad ---
  paxKeyPress(key: string): void {
    if (key === 'C') {
      this.paxInput = '';
      this.guestCount = 0;
    } else if (key === '⌫') {
      this.paxInput = this.paxInput.slice(0, -1);
      this.guestCount = this.paxInput ? parseInt(this.paxInput, 10) : 0;
    } else {
      if (this.paxInput.length < 2) {
        this.paxInput += key;
        this.guestCount = parseInt(this.paxInput, 10);
      }
    }
  }

  get paxDisplay(): string {
    return this.paxInput || '';
  }

  confirmPax(): void {
    if (this.guestCount <= 0) return;
    this.showPaxSelector = false;
    this.loadExistingOrders();
  }

  cancelPax(): void {
    this.showPaxSelector = false;
    this.guestCount = 0;
    this.paxInput = '';
    this.close.emit();
  }

  // --- Menu / Cart ---
  get filteredItems(): MenuItem[] {
    let items = this.menuItems.filter(i => i.isAvailable && !i.is86d);
    if (this.selectedCategory) {
      items = items.filter(i => i.categoryId === this.selectedCategory);
    }
    if (this.searchQuery) {
      const q = this.searchQuery.toLowerCase();
      items = items.filter(i => i.name.toLowerCase().includes(q));
    }
    return items;
  }

  get cartItemCount(): number {
    return this.cart.reduce((sum, item) => sum + item.quantity, 0);
  }

  get subtotal(): number {
    return this.cart.reduce((sum, item) => sum + (item.menuItem.price * item.quantity), 0);
  }

  get tax(): number {
    return this.subtotal * 0.1;
  }

  get total(): number {
    return this.subtotal + this.tax;
  }

  selectCategory(id: number | null): void {
    this.selectedCategory = this.selectedCategory === id ? null : id;
  }

  addToCart(item: MenuItem): void {
    const existing = this.cart.find(c => c.menuItem.id === item.id);
    if (existing) {
      existing.quantity++;
    } else {
      this.cart.push({ menuItem: item, quantity: 1, notes: '' });
    }
  }

  incrementItem(index: number): void {
    this.cart[index].quantity++;
  }

  decrementItem(index: number): void {
    if (this.cart[index].quantity > 1) {
      this.cart[index].quantity--;
    } else {
      this.cart.splice(index, 1);
    }
  }

  removeItem(index: number): void {
    this.cart.splice(index, 1);
  }

  getQuantityInCart(itemId: number): number {
    const item = this.cart.find(c => c.menuItem.id === itemId);
    return item ? item.quantity : 0;
  }

  requestClose(): void {
    if (this.cart.length > 0) {
      this.showDiscardDialog = true;
    } else {
      this.close.emit();
    }
  }

  confirmDiscard(): void {
    this.cart = [];
    this.showDiscardDialog = false;
    this.close.emit();
  }

  cancelDiscard(): void {
    this.showDiscardDialog = false;
  }

  cancelConfirm(): void {
    this.showConfirmDialog = false;
  }

  confirmSubmit(): void {
    if (this.cart.length === 0 || !this.table) return;
    const currentUser = this.auth.currentUser;

    const toStation = (catId: number): 'kitchen' | 'bar' | 'juice_bar' => {
      if (catId <= 5) return 'kitchen';
      if (catId <= 7) return 'bar';
      return 'juice_bar';
    };

    this.orderService.createOrder({
      tableId: this.table.id,
      tableNumber: this.table.number,
      waiterId: currentUser?.id || 0,
      guestCount: this.guestCount,
      items: this.cart.map(item => ({
        menuItemId: item.menuItem.id,
        name: item.menuItem.name,
        quantity: item.quantity,
        unitPrice: item.menuItem.price,
        station: toStation(item.menuItem.categoryId),
      })),
    }).subscribe(result => {
      if (result.id > 0) {
        this.tableService.occupyTable(this.table!.id, this.guestCount);
        this.kitchenService.loadTickets();
      }
      this.showConfirmDialog = false;
      this.loadExistingOrders();
      this.cart = [];
    });
  }

  getCategoryName(id: number): string {
    return this.categories.find(c => c.id === id)?.name?.toUpperCase() || '';
  }

  confirmSettle(): void {
    if (!this.table || this.existingOrders.length === 0) return;
    this.processingPayment = true;
    const userId = this.auth.currentUser?.id || 1;
    let completed = 0;
    const total = this.existingOrders.length;

    for (const order of this.existingOrders) {
      this.paymentService.processPayment(order.id, order.total, this.selectedPaymentMethod, userId).subscribe(() => {
        this.orderService.updateOrderStatus(order.id, 'completed');
        completed++;
        if (completed === total) {
          this.tableService.updateTableStatus(this.table!.id, 'available');
          this.processingPayment = false;
          this.showSettleDialog = false;
          this.close.emit();
        }
      });
    }
  }
}
