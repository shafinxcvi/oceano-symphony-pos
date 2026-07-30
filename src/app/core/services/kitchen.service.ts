import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, of, tap, map } from 'rxjs';
import { KitchenTicket, KitchenTicketItem, TicketStation } from '../models/order.model';
import { environment } from '../../../environments/environment';

interface ApiTicket {
  id: number; orderId: number; orderNumber: string; station: string;
  status: string; createdAt: string; startedAt?: string; completedAt?: string;
  priority: number; isFlagged: boolean; flagColor?: string;
  items: { id: number; orderItemId: number; menuItemName: string; quantity: number; status: string; specialInstructions?: string; }[];
}

@Injectable({ providedIn: 'root' })
export class KitchenService {
  private ticketsSubject = new BehaviorSubject<KitchenTicket[]>([]);
  tickets$ = this.ticketsSubject.asObservable();

  private apiUrl = `${environment.apiUrl}/order/kitchen`;

  constructor(private http: HttpClient) {
    this.loadTickets();
  }

  loadTickets(): void {
    this.http.get<ApiTicket[]>(`${this.apiUrl}/tickets`).pipe(
      map(tickets => tickets.map(t => this.mapTicket(t))),
      tap(tickets => this.ticketsSubject.next(tickets)),
      catchError(err => { console.error('Failed to load kitchen tickets', err); return of([]); })
    ).subscribe();
  }

  private mapTicket(t: ApiTicket): KitchenTicket {
    const stationMap: Record<string, TicketStation> = {
      'MainKitchen': 'kitchen', 'Bar': 'bar', 'JuiceBar': 'juice_bar',
      'GrillStation': 'grill_station', 'PastryStation': 'pastry_station',
    };
    const statusMap: Record<string, KitchenTicket['status']> = {
      'Pending': 'new', 'Preparing': 'in_progress', 'Ready': 'ready', 'Completed': 'ready',
    };
    const itemStatusMap: Record<string, KitchenTicketItem['status']> = {
      'Pending': 'pending', 'Preparing': 'in_progress', 'Ready': 'completed',
    };

    const elapsed = t.startedAt
      ? Math.floor((Date.now() - new Date(t.startedAt).getTime()) / 60000)
      : Math.floor((Date.now() - new Date(t.createdAt).getTime()) / 60000);

    return {
      id: t.id,
      orderId: t.orderId,
      orderNumber: t.orderNumber,
      tableNumber: t.orderId,
      station: stationMap[t.station] || 'kitchen',
      items: t.items.map(i => ({
        id: i.id,
        orderItemId: i.orderItemId,
        name: i.menuItemName,
        quantity: i.quantity,
        modifiers: [],
        specialInstructions: i.specialInstructions,
        status: itemStatusMap[i.status] || 'pending',
      })),
      status: statusMap[t.status] || 'new',
      createdAt: new Date(t.createdAt),
      startedAt: t.startedAt ? new Date(t.startedAt) : undefined,
      completedAt: t.completedAt ? new Date(t.completedAt) : undefined,
      priority: t.priority > 0 ? 'urgent' : 'normal',
      elapsedMinutes: elapsed,
      isFlagged: t.isFlagged,
      flagColor: t.flagColor,
    };
  }

  updateTicketItemStatus(ticketId: number, itemId: number, status: 'in_progress' | 'completed'): void {
    const apiStatus = status === 'completed' ? 'Ready' : 'Preparing';
    this.http.put(`${this.apiUrl}/tickets/${ticketId}/status`, { status: apiStatus }).pipe(
      catchError(err => { console.error('Failed to update kitchen ticket', err); return of(null); })
    ).subscribe(() => {
      const tickets = this.ticketsSubject.value.map(t => {
        if (t.id === ticketId) {
          const items = t.items.map(item =>
            item.id === itemId ? { ...item, status } : item
          );
          const allComplete = items.every(item => item.status === 'completed');
          const anyInProgress = items.some(item => item.status === 'in_progress');
          const newStatus: KitchenTicket['status'] = allComplete ? 'ready' : anyInProgress ? 'in_progress' : 'new';
          return { ...t, items, status: newStatus };
        }
        return t;
      });
      this.ticketsSubject.next(tickets);
    });
  }

  getTicketsByStation(station: TicketStation): Observable<KitchenTicket[]> {
    return new Observable(subscriber => {
      this.tickets$.subscribe(tickets => subscriber.next(tickets.filter(t => t.station === station)));
    });
  }

  createTicket(data: {
    orderId: number;
    tableNumber: number;
    station: TicketStation;
    items: { name: string; quantity: number; modifiers: string[] }[];
  }): void {
    // Tickets are auto-created by the backend when an order is created
    this.loadTickets();
  }
}
