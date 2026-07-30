import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { BehaviorSubject, Observable, map, catchError, of, tap } from 'rxjs';
import { Category, MenuItem } from '../models/menu.model';
import { environment } from '../../../environments/environment';

interface ApiCategory { id: number; name: string; sortOrder: number; isActive: boolean; }
interface ApiMenuItem { id: number; name: string; price: number; description?: string; imageUrl?: string; categoryId: number; categoryName: string; isAvailable: boolean; is86: boolean; sortOrder: number; }

@Injectable({ providedIn: 'root' })
export class MenuService {
  private categoriesSubject = new BehaviorSubject<Category[]>([]);
  categories$ = this.categoriesSubject.asObservable();

  private menuItemsSubject = new BehaviorSubject<MenuItem[]>([]);
  menuItems$ = this.menuItemsSubject.asObservable();

  private apiUrl = `${environment.apiUrl}/menu`;

  constructor(private http: HttpClient) {
    this.loadCategories();
    this.loadMenuItems();
  }

  loadCategories(): void {
    this.http.get<ApiCategory[]>(`${this.apiUrl}/categories`).pipe(
      map(cats => cats.map(c => ({ id: c.id, name: c.name, sortOrder: c.sortOrder, isActive: c.isActive }))),
      catchError(err => { console.error('Failed to load categories', err); return of([]); })
    ).subscribe(cats => this.categoriesSubject.next(cats));
  }

  loadMenuItems(categoryId?: number, availableOnly?: boolean): void {
    let params = new HttpParams();
    if (categoryId) params = params.set('categoryId', categoryId.toString());
    if (availableOnly) params = params.set('availableOnly', 'true');

    this.http.get<ApiMenuItem[]>(`${this.apiUrl}/items`, { params }).pipe(
      map(items => items.map(i => ({
        id: i.id,
        name: i.name,
        price: i.price,
        description: i.description || '',
        imageUrl: i.imageUrl,
        categoryId: i.categoryId,
        categoryName: i.categoryName,
        isAvailable: i.isAvailable,
        is86d: i.is86,
        is86: i.is86,
        prepTimeMinutes: 10,
      }))),
      catchError(err => { console.error('Failed to load menu items', err); return of([]); })
    ).subscribe(items => this.menuItemsSubject.next(items));
  }

  getItemsByCategory(categoryId: number): Observable<MenuItem[]> {
    return new Observable(subscriber => {
      this.menuItems$.subscribe(items => {
        subscriber.next(items.filter(i => i.categoryId === categoryId));
      });
    });
  }

  toggle86(itemId: number): void {
    const item = this.menuItemsSubject.value.find(i => i.id === itemId);
    if (!item) return;
    const newValue = !item.is86d;
    this.http.put(`${this.apiUrl}/items/${itemId}/86`, { is86: newValue }).pipe(
      catchError(err => { console.error('Failed to toggle 86', err); return of(null); })
    ).subscribe(() => {
      const items = this.menuItemsSubject.value.map(i =>
        i.id === itemId ? { ...i, is86d: newValue, isAvailable: !newValue } : i
      );
      this.menuItemsSubject.next(items);
    });
  }

  createCategory(data: { name: string; sortOrder: number }): Observable<any> {
    return this.http.post(`${this.apiUrl}/categories`, data).pipe(
      tap(() => this.loadCategories()),
      catchError(err => { console.error('Failed to create category', err); return of(null); })
    );
  }

  updateCategory(id: number, data: { name: string; sortOrder: number; isActive: boolean }): Observable<boolean> {
    return this.http.put<void>(`${this.apiUrl}/categories/${id}`, data).pipe(
      map(() => { this.loadCategories(); return true; }),
      catchError(err => { console.error('Failed to update category', err); return of(false); })
    );
  }

  deleteCategory(id: number): Observable<boolean> {
    return this.http.delete<void>(`${this.apiUrl}/categories/${id}`).pipe(
      map(() => { this.loadCategories(); return true; }),
      catchError(err => { console.error('Failed to delete category', err); return of(false); })
    );
  }

  createMenuItem(data: { name: string; price: number; description?: string; imageUrl?: string; categoryId: number; isAvailable: boolean }): Observable<any> {
    return this.http.post(`${this.apiUrl}/items`, data).pipe(
      tap(() => this.loadMenuItems()),
      catchError(err => { console.error('Failed to create menu item', err); return of(null); })
    );
  }

  updateMenuItem(id: number, data: { name: string; price: number; description?: string; imageUrl?: string; isAvailable: boolean }): Observable<boolean> {
    return this.http.put<void>(`${this.apiUrl}/items/${id}`, data).pipe(
      map(() => { this.loadMenuItems(); return true; }),
      catchError(err => { console.error('Failed to update menu item', err); return of(false); })
    );
  }

  deleteMenuItem(id: number): Observable<boolean> {
    return this.http.delete<void>(`${this.apiUrl}/items/${id}`).pipe(
      map(() => { this.loadMenuItems(); return true; }),
      catchError(err => { console.error('Failed to delete menu item', err); return of(false); })
    );
  }
}
