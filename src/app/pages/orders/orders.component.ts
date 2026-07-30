import { Component, OnInit } from '@angular/core';
import { OrderService } from '../../core/services/order.service';
import { AuthService } from '../../core/services/auth.service';
import { Order, OrderItem, OrderStatus } from '../../core/models';

interface TableGroup {
  tableName: string;
  tableId: number;
  orders: Order[];
  totalAmount: number;
  totalItems: number;
}

@Component({
  selector: 'os-orders',
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.scss'],
})
export class OrdersComponent implements OnInit {
  orders: Order[] = [];
  activeFilter: 'all' | OrderStatus = 'all';
  expandedTables = new Set<string>();
  showRemoveDialog = false;
  removeTargetOrderId: number | null = null;
  removeTargetItemId: number | null = null;
  removeTargetItemName = '';

  constructor(
    private orderService: OrderService,
    private authService: AuthService,
  ) {}

  ngOnInit(): void {
    this.orderService.orders$.subscribe(orders => {
      this.orders = orders;
      this.initExpanded();
    });
  }

  get canCancel(): boolean {
    return this.authService.hasRole('admin', 'manager');
  }

  get filteredOrders(): Order[] {
    if (this.activeFilter === 'all') return this.orders;
    return this.orders.filter(o => o.status === this.activeFilter);
  }

  get tableGroups(): TableGroup[] {
    const map = new Map<string, TableGroup>();
    for (const order of this.filteredOrders) {
      const key = order.tableName || `Table ${order.tableId}`;
      if (!map.has(key)) {
        map.set(key, {
          tableName: key,
          tableId: order.tableId,
          orders: [],
          totalAmount: 0,
          totalItems: 0,
        });
      }
      const group = map.get(key)!;
      group.orders.push(order);
      group.totalAmount += order.total;
      group.totalItems += order.items.length;
    }
    return Array.from(map.values()).sort((a, b) => a.tableName.localeCompare(b.tableName));
  }

  private initExpanded(): void {
    for (const group of this.tableGroups) {
      if (!this.expandedTables.has(group.tableName)) {
        this.expandedTables.add(group.tableName);
      }
    }
  }

  toggleTable(name: string): void {
    if (this.expandedTables.has(name)) {
      this.expandedTables.delete(name);
    } else {
      this.expandedTables.add(name);
    }
  }

  isTableExpanded(name: string): boolean {
    return this.expandedTables.has(name);
  }

  getCount(status: string): number {
    if (status === 'all') return this.orders.length;
    return this.orders.filter(o => o.status === status).length;
  }

  getStatusCounts(): { status: string; count: number }[] {
    return [
      { status: 'all', count: this.orders.length },
      { status: 'pending', count: this.getCount('pending') },
      { status: 'preparing', count: this.getCount('preparing') },
      { status: 'ready', count: this.getCount('ready') },
      { status: 'completed', count: this.getCount('completed') },
      { status: 'cancelled', count: this.getCount('cancelled') },
    ];
  }

  setFilter(status: string): void {
    this.activeFilter = status as any;
  }

  updateStatus(order: Order, status: OrderStatus): void {
    this.orderService.updateOrderStatus(order.id, status);
  }

  cancelOrder(order: Order): void {
    if (!window.confirm(`Cancel order #${order.id}?`)) return;
    this.orderService.cancelOrder(order.id);
  }

  canRemoveItem(order: Order): boolean {
    return this.canCancel && (order.status === 'pending' || order.status === 'confirmed' || order.status === 'preparing');
  }

  openRemoveDialog(orderId: number, itemId: number, itemName: string): void {
    this.removeTargetOrderId = orderId;
    this.removeTargetItemId = itemId;
    this.removeTargetItemName = itemName;
    this.showRemoveDialog = true;
  }

  confirmRemoveItem(reason: string): void {
    if (this.removeTargetOrderId == null || this.removeTargetItemId == null) return;
    this.orderService.removeOrderItem(this.removeTargetOrderId, this.removeTargetItemId, reason).subscribe();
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

  formatTime(date: Date): string {
    return new Date(date).toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: false });
  }
}
