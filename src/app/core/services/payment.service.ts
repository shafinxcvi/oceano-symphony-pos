import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, map, catchError, of } from 'rxjs';
import { Payment, PaymentMethod, DailyReport } from '../models/payment.model';
import { environment } from '../../../environments/environment';

interface ApiPayment {
  id: number; orderId: number; orderNumber: string; processedByName?: string;
  method: string; status: string; amount: number; tipAmount: number;
  changeAmount: number; referenceNumber?: string; createdAt: string; completedAt?: string;
}

interface ApiDashboard {
  totalTables: number; availableTables: number; occupiedTables: number;
  pendingOrders: number; preparingOrders: number; readyOrders: number;
  todaySales: number; todayOrders: number;
}

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private paymentsSubject = new BehaviorSubject<Payment[]>([]);
  payments$ = this.paymentsSubject.asObservable();

  private apiUrl = `${environment.apiUrl}/payment`;

  constructor(private http: HttpClient) {}

  processPayment(orderId: number, amount: number, method: PaymentMethod, cashierId: number): Observable<Payment> {
    const methodMap: Record<string, string> = {
      'cash': 'Cash', 'card': 'CreditCard', 'qr': 'QRPayment', 'mobile': 'EWallet',
    };
    const payload = {
      orderId,
      method: methodMap[method] || method,
      amount,
      tipAmount: 0,
    };

    return this.http.post<ApiPayment>(this.apiUrl, payload).pipe(
      map(p => this.mapPayment(p)),
      catchError(err => { console.error('Payment failed', err); return of({} as Payment); })
    );
  }

  private mapPayment(p: ApiPayment): Payment {
    return {
      id: p.id,
      orderId: p.orderId,
      orderNumber: p.orderNumber,
      amount: p.amount,
      method: p.method as PaymentMethod,
      status: p.status === 'Completed' ? 'completed' : p.status.toLowerCase() as any,
      processedByName: p.processedByName,
      processedAt: new Date(p.createdAt),
      completedAt: p.completedAt ? new Date(p.completedAt) : undefined,
      tipAmount: p.tipAmount,
      changeAmount: p.changeAmount,
      receiptNumber: `RCP-${p.id}`,
      referenceNumber: p.referenceNumber,
    };
  }

  getDailyReport(): Observable<DailyReport> {
    // The backend doesn't have a full report endpoint yet, so we use dashboard + payments
    return this.http.get<ApiDashboard>(`${this.apiUrl}/dashboard`).pipe(
      map(d => ({
        date: new Date().toISOString().split('T')[0],
        totalSales: d.todaySales,
        totalOrders: d.todayOrders,
        averageOrderValue: d.todayOrders > 0 ? d.todaySales / d.todayOrders : 0,
        paymentBreakdown: [
          { method: 'card' as PaymentMethod, count: 0, total: 0 },
          { method: 'cash' as PaymentMethod, count: 0, total: 0 },
          { method: 'qr' as PaymentMethod, count: 0, total: 0 },
          { method: 'mobile' as PaymentMethod, count: 0, total: 0 },
        ],
        topItems: [],
        hourlyBreakdown: Array.from({ length: 14 }, (_, i) => ({
          hour: i + 10, orders: 0, sales: 0,
        })),
      })),
      catchError(err => { console.error('Failed to load dashboard', err); return of({
        date: new Date().toISOString().split('T')[0],
        totalSales: 0, totalOrders: 0, averageOrderValue: 0,
        paymentBreakdown: [], topItems: [], hourlyBreakdown: [],
      }); })
    );
  }

  getDashboardSummary(): Observable<ApiDashboard | null> {
    return this.http.get<ApiDashboard>(`${this.apiUrl}/dashboard`).pipe(
      catchError(err => { console.error('Failed to load dashboard', err); return of(null); })
    );
  }
}
