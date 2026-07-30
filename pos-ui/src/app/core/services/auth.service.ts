import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, tap, map, catchError, of } from 'rxjs';
import { User, AuthSession, AuthLoginResponse, UserRole } from '../models/user.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private sessionSubject = new BehaviorSubject<AuthSession | null>(this.loadSession());
  session$ = this.sessionSubject.asObservable();

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  get currentUser(): User | null {
    return this.sessionSubject.value?.user ?? null;
  }

  get isAuthenticated(): boolean {
    return this.sessionSubject.value !== null;
  }

  login(pin: string): Observable<AuthSession | null> {
    return this.http.post<AuthLoginResponse>(`${this.apiUrl}/auth/login`, { pin }).pipe(
      map(res => {
        const roleMap: Record<string, UserRole> = {
          'Admin': 'admin', 'Manager': 'manager', 'Cashier': 'cashier',
          'Waiter': 'waiter', 'Kitchen': 'kitchen', 'Bartender': 'bartender', 'JuiceBar': 'juice_bar',
        };
        const user: User = {
          id: res.userId,
          name: res.fullName,
          role: roleMap[res.role] || 'waiter',
          active: true,
        };
        const session: AuthSession = {
          user,
          token: res.token,
          loginTime: new Date(),
          expiresAt: new Date(res.expiresAt),
        };
        localStorage.setItem('pos_token', res.token);
        localStorage.setItem('pos_session', JSON.stringify(session));
        this.sessionSubject.next(session);
        return session;
      }),
      catchError(err => {
        console.error('Login failed', err);
        return of(null);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('pos_token');
    localStorage.removeItem('pos_session');
    this.sessionSubject.next(null);
  }

  hasRole(...roles: UserRole[]): boolean {
    const user = this.currentUser;
    return user ? roles.includes(user.role) : false;
  }

  getUsers(): Observable<User[]> {
    return this.http.get<any[]>(`${this.apiUrl}/auth/users`).pipe(
      map(users => users.map(u => ({
        id: u.id,
        name: u.fullName,
        role: this.mapRole(u.role),
        active: u.isActive,
      }))),
      catchError(err => { console.error('Failed to load users', err); return of([]); })
    );
  }

  createUser(data: { fullName: string; pin: string; role: string }): Observable<any> {
    return this.http.post(`${this.apiUrl}/auth/users`, {
      fullName: data.fullName,
      pin: data.pin,
      role: this.mapRoleReverse(data.role),
    }).pipe(
      catchError(err => { console.error('Failed to create user', err); return of(null); })
    );
  }

  updateUser(id: number, data: { fullName: string; role: string; isActive: boolean }): Observable<boolean> {
    return this.http.put<void>(`${this.apiUrl}/auth/users/${id}`, {
      fullName: data.fullName,
      role: this.mapRoleReverse(data.role),
      isActive: data.isActive,
    }).pipe(
      map(() => true),
      catchError(err => { console.error('Failed to update user', err); return of(false); })
    );
  }

  adminChangePin(id: number, newPin: string): Observable<boolean> {
    return this.http.put<void>(`${this.apiUrl}/auth/users/${id}/pin`, { newPin }).pipe(
      map(() => true),
      catchError(err => { console.error('Failed to change PIN', err); return of(false); })
    );
  }

  deleteUser(id: number): Observable<boolean> {
    return this.http.delete<void>(`${this.apiUrl}/auth/users/${id}`).pipe(
      map(() => true),
      catchError(err => { console.error('Failed to delete user', err); return of(false); })
    );
  }

  checkPin(pin: string): Observable<boolean> {
    return this.http.post<{ available: boolean }>(`${this.apiUrl}/auth/check-pin`, { pin }).pipe(
      map(res => res.available),
      catchError(() => of(true))
    );
  }

  private mapRole(role: string): UserRole {
    const map: Record<string, UserRole> = {
      'Admin': 'admin', 'Manager': 'manager', 'Cashier': 'cashier',
      'Waiter': 'waiter', 'Kitchen': 'kitchen', 'Bartender': 'bartender', 'JuiceBar': 'juice_bar',
    };
    return map[role] || 'waiter';
  }

  private mapRoleReverse(role: string): string {
    const map: Record<string, string> = {
      'admin': 'Admin', 'manager': 'Manager', 'cashier': 'Cashier',
      'waiter': 'Waiter', 'kitchen': 'Kitchen', 'bartender': 'Bartender', 'juice_bar': 'JuiceBar',
    };
    return map[role] || 'Waiter';
  }

  private loadSession(): AuthSession | null {
    try {
      const data = localStorage.getItem('pos_session');
      if (data) {
        const session = JSON.parse(data) as AuthSession;
        if (new Date(session.expiresAt) > new Date()) {
          return session;
        }
        localStorage.removeItem('pos_session');
        localStorage.removeItem('pos_token');
      }
    } catch {}
    return null;
  }
}
