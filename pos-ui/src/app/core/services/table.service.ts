import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, map, catchError, of, tap } from 'rxjs';
import { RestaurantTable, TableStatus } from '../models/table.model';
import { environment } from '../../../environments/environment';

interface ApiTable { id: number; name: string; capacity: number; guestCount: number; status: string; section: string; area?: string; occupiedAt?: string; runningBillTotal: number; }

@Injectable({ providedIn: 'root' })
export class TableService {
  private tablesSubject = new BehaviorSubject<RestaurantTable[]>([]);
  tables$ = this.tablesSubject.asObservable();

  private apiUrl = `${environment.apiUrl}/table`;

  constructor(private http: HttpClient) {
    this.loadTables();
  }

  loadTables(): void {
    this.http.get<ApiTable[]>(this.apiUrl).pipe(
      map(tables => tables.map(t => this.mapTable(t))),
      catchError(err => { console.error('Failed to load tables', err); return of([]); })
    ).subscribe(tables => this.tablesSubject.next(tables));
  }

  private mapTable(t: ApiTable): RestaurantTable {
    return {
      id: t.id,
      number: t.id,
      name: t.name,
      section: t.section,
      area: t.area,
      capacity: t.capacity,
      guestCount: t.guestCount || 0,
      status: this.mapStatus(t.status),
      occupiedAt: t.occupiedAt ? new Date(t.occupiedAt + (t.occupiedAt.endsWith('Z') ? '' : 'Z')) : undefined,
      seatedAt: t.occupiedAt ? new Date(t.occupiedAt + (t.occupiedAt.endsWith('Z') ? '' : 'Z')) : undefined,
      runningBillTotal: t.runningBillTotal,
    };
  }

  private mapStatus(status: string): TableStatus {
    const map: Record<string, TableStatus> = {
      'Available': 'available', 'Occupied': 'occupied',
      'PaymentInProgress': 'payment_in_progress', 'Reserved': 'reserved',
      'OutOfService': 'out_of_service',
    };
    return map[status] || 'available';
  }

  private mapStatusReverse(status: TableStatus): string {
    const map: Record<string, string> = {
      'available': 'Available', 'occupied': 'Occupied',
      'reserved': 'Reserved', 'cleaning': 'OutOfService',
      'payment_in_progress': 'PaymentInProgress', 'out_of_service': 'OutOfService',
    };
    return map[status] || 'Available';
  }

  updateTableStatus(tableId: number, status: TableStatus): void {
    const apiStatus = this.mapStatusReverse(status);
    this.http.put(`${this.apiUrl}/${tableId}/status`, { status: apiStatus }).pipe(
      catchError(err => { console.error('Failed to update table status', err); return of(null); })
    ).subscribe(() => {
      const tables = this.tablesSubject.value.map(t =>
        t.id === tableId ? { ...t, status, guestCount: status === 'available' ? 0 : t.guestCount } : t
      );
      this.tablesSubject.next(tables);
    });
  }

  occupyTable(tableId: number, guestCount: number): void {
    this.http.post(`${this.apiUrl}/${tableId}/occupy`, { guestCount }).pipe(
      catchError(err => { console.error('Failed to occupy table', err); return of(null); })
    ).subscribe(() => {
      const tables = this.tablesSubject.value.map(t =>
        t.id === tableId ? { ...t, status: 'occupied' as TableStatus, guestCount, occupiedAt: new Date() } : t
      );
      this.tablesSubject.next(tables);
    });
  }

  getStats(): Observable<{ total: number; available: number; occupied: number; reserved: number }> {
    return new Observable(subscriber => {
      this.tables$.subscribe(tables => {
        subscriber.next({
          total: tables.length,
          available: tables.filter(t => t.status === 'available').length,
          occupied: tables.filter(t => t.status === 'occupied').length,
          reserved: tables.filter(t => t.status === 'reserved' || t.status === 'payment_in_progress').length,
        });
      });
    });
  }

  createTable(data: { name: string; capacity: number; section: string; area?: string }): Observable<ApiTable | null> {
    return this.http.post<ApiTable>(this.apiUrl, data).pipe(
      tap(() => this.loadTables()),
      catchError(err => { console.error('Failed to create table', err); return of(null); })
    );
  }

  updateTable(id: number, data: { name: string; capacity: number; section: string; area?: string }): Observable<boolean> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, data).pipe(
      map(() => { this.loadTables(); return true; }),
      catchError(err => { console.error('Failed to update table', err); return of(false); })
    );
  }

  deleteTable(id: number): Observable<boolean> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      map(() => { this.loadTables(); return true; }),
      catchError(err => { console.error('Failed to delete table', err); return of(false); })
    );
  }
}
