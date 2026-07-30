import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, map, catchError, of, tap } from 'rxjs';
import { Order, OrderItem, OrderStatus, TicketStation } from '../models/order.model';
import { environment } from '../../../environments/environment';

interface ApiOrder {
  id: number; orderNumber: string; status: string; orderType: string;
  tableId?: number; tableName?: string; createdByUserId: number; createdByName: string;
  guestCount: number; subTotal: number; taxAmount: number; discountAmount: number;
  totalAmount: number; specialInstructions?: string;
  createdAt: string; confirmedAt?: string; completedAt?: string;
  items?: ApiOrderItem[];
}

interface ApiOrderItem {
  id: number; menuItemId: number; menuItemName?: string; name?: string;
  quantity: number; unitPrice: number; totalPrice: number;
  status: string; specialInstructions?: string; cancellationReason?: string;
  modifiers?: { id: number; modifierOptionId: number; optionName: string; additionalPrice: number; }[];
}

@Injectable({ providedIn: 'root' })
export class OrderService {
  private ordersSubject = new BehaviorSubject<Order[]>([]);
  orders$ = this.ordersSubject.asObservable();

  private apiUrl = `${environment.apiUrl}/order`;

  constructor(private http: HttpClient) {
    this.loadActiveOrders();
  }

  loadActiveOrders(): void {
    this.http.get<ApiOrder[]>(`${this.apiUrl}/active`).pipe(
      map(orders => orders.map(o => this.mapOrder(o, o.items))),
      tap(orders => this.ordersSubject.next(orders)),
      catchError(err => { console.error('Failed to load orders', err); return of([]); })
    ).subscribe();
  }

  loadAllOrders(status?: string): void {
    let url = this.apiUrl;
    if (status) url += `?status=${status}`;
    this.http.get<ApiOrder[]>(url).pipe(
      map(orders => orders.map(o => this.mapOrder(o, o.items))),
      tap(orders => this.ordersSubject.next(orders)),
      catchError(err => { console.error('Failed to load orders', err); return of([]); })
    ).subscribe();
  }

  private mapOrder(o: ApiOrder, items?: ApiOrderItem[]): Order {
    return {
      id: o.id,
      orderNumber: o.orderNumber,
      tableId: o.tableId || 0,
      tableName: o.tableName,
      createdByUserId: o.createdByUserId,
      createdByName: o.createdByName,
      waiterId: o.createdByUserId,
      status: this.mapOrderStatus(o.status),
      items: (items || []).map(i => ({
        id: i.id,
        menuItemId: i.menuItemId,
        name: i.menuItemName || i.name || '',
        quantity: i.quantity,
        unitPrice: i.unitPrice,
        totalPrice: i.totalPrice,
        status: i.status as any,
        cancellationReason: i.cancellationReason,
        modifiers: (i.modifiers || []).map(m => ({
          modifierName: '',
          optionName: m.optionName,
          price: m.additionalPrice,
        })),
      })),
      subtotal: o.subTotal,
      tax: o.taxAmount,
      total: o.totalAmount,
      discountAmount: o.discountAmount,
      guestCount: o.guestCount,
      createdAt: new Date(o.createdAt),
      confirmedAt: o.confirmedAt ? new Date(o.confirmedAt) : undefined,
      completedAt: o.completedAt ? new Date(o.completedAt) : undefined,
      specialInstructions: o.specialInstructions,
    };
  }

  private mapOrderStatus(status: string): OrderStatus {
    const map: Record<string, OrderStatus> = {
      'Pending': 'pending', 'Confirmed': 'confirmed', 'Preparing': 'preparing',
      'Ready': 'ready', 'Completed': 'completed', 'Cancelled': 'cancelled',
      'Served': 'completed',
    };
    return map[status] || 'pending';
  }

  updateOrderStatus(orderId: number, status: OrderStatus): void {
    const apiStatus = status.charAt(0).toUpperCase() + status.slice(1);
    this.http.put(`${this.apiUrl}/${orderId}/status`, { status: apiStatus, notes: '' }).pipe(
      catchError(err => { console.error('Failed to update order status', err); return of(null); })
    ).subscribe(() => {
      const orders = this.ordersSubject.value.map(o =>
        o.id === orderId ? { ...o, status, updatedAt: new Date() } : o
      );
      this.ordersSubject.next(orders);
    });
  }

  cancelOrder(orderId: number): void {
    this.updateOrderStatus(orderId, 'cancelled');
  }

  removeOrderItem(orderId: number, itemId: number, reason: string): Observable<Order | null> {
    return this.http.delete<ApiOrder>(`${this.apiUrl}/${orderId}/items/${itemId}`, { body: { reason } }).pipe(
      map(o => this.mapOrder(o, o.items)),
      tap(updatedOrder => {
        const orders = this.ordersSubject.value.map(o =>
          o.id === orderId ? updatedOrder : o
        );
        this.ordersSubject.next(orders);
      }),
      catchError(err => { console.error('Failed to remove order item', err); return of(null); })
    );
  }

  getActiveOrders(): Observable<Order[]> {
    return new Observable(subscriber => {
      this.orders$.subscribe(orders => {
        subscriber.next(orders.filter(o => !['completed', 'cancelled'].includes(o.status)));
      });
    });
  }

  getOrdersByWaiter(waiterId: number): Observable<Order[]> {
    return new Observable(subscriber => {
      this.orders$.subscribe(orders => {
        subscriber.next(orders.filter(o => o.waiterId === waiterId));
      });
    });
  }

  getUserTopItems(waiterId: number): { name: string; count: number; revenue: number }[] {
    const orders = this.ordersSubject.value.filter(o => o.waiterId === waiterId);
    const itemMap = new Map<string, { count: number; revenue: number }>();
    for (const order of orders) {
      for (const item of order.items) {
        const existing = itemMap.get(item.name) || { count: 0, revenue: 0 };
        existing.count += item.quantity;
        existing.revenue += item.totalPrice;
        itemMap.set(item.name, existing);
      }
    }
    return Array.from(itemMap.entries())
      .map(([name, data]) => ({ name, ...data }))
      .sort((a, b) => b.count - a.count)
      .slice(0, 4);
  }

  getOrdersByTable(tableId: number): Observable<Order[]> {
    return this.http.get<ApiOrder[]>(`${this.apiUrl}/table/${tableId}`).pipe(
      map(orders => orders.map(o => this.mapOrder(o, o.items))),
      catchError(err => { console.error('Failed to load table orders', err); return of([]); })
    );
  }

  getOrderById(id: number): Order | undefined {
    return this.ordersSubject.value.find(o => o.id === id);
  }

  createOrder(orderData: {
    tableId: number;
    tableNumber?: number;
    waiterId: number;
    guestCount: number;
    items: { menuItemId: number; name: string; quantity: number; unitPrice: number; station: TicketStation }[];
  }): Observable<{ id: number; orderNumber: string; totalAmount: number }> {
    const payload = {
      tableId: orderData.tableId,
      orderType: 'DineIn',
      guestCount: orderData.guestCount,
      items: orderData.items.map(item => ({
        menuItemId: item.menuItemId,
        quantity: item.quantity,
      })),
    };

    return this.http.post<{ id: number; orderNumber: string; totalAmount: number }>(this.apiUrl, payload).pipe(
      tap(result => {
        const order: Order = {
          id: result.id,
          orderNumber: result.orderNumber,
          tableId: orderData.tableId,
          tableNumber: orderData.tableNumber,
          waiterId: orderData.waiterId,
          status: 'confirmed',
          guestCount: orderData.guestCount,
          items: orderData.items.map((item, i) => ({
            id: i + 1,
            menuItemId: item.menuItemId,
            name: item.name,
            quantity: item.quantity,
            unitPrice: item.unitPrice,
            totalPrice: item.unitPrice * item.quantity,
            status: 'confirmed',
            station: item.station,
            modifiers: [],
          })),
          subtotal: result.totalAmount / 1.06,
          tax: result.totalAmount * 0.06 / 1.06,
          total: result.totalAmount,
          createdAt: new Date(),
        };
        this.ordersSubject.next([...this.ordersSubject.value, order]);
      }),
      catchError(err => { console.error('Failed to create order', err); return of({ id: 0, orderNumber: '', totalAmount: 0 }); })
    );
  }
}
