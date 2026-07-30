import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { LayoutService } from '../../../core/services/layout.service';
import { Subscription, filter } from 'rxjs';

interface NavItem {
  icon: string;
  label: string;
  route: string;
  roles?: string[];
  badge?: number;
}

@Component({
  selector: 'os-sidebar',
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss'],
})
export class SidebarComponent implements OnInit, OnDestroy {
  mobileOpen = false;
  activeRoute = '';
  private sub!: Subscription;

  navItems: NavItem[] = [
    { icon: 'dashboard', label: 'Dashboard', route: '/dashboard' },
    { icon: 'table_restaurant', label: 'Tables', route: '/tables' },
    { icon: 'restaurant_menu', label: 'Menu', route: '/menu' },
    { icon: 'receipt_long', label: 'Orders', route: '/orders', badge: 5 },
    { icon: 'analytics', label: 'Reports', route: '/reports', roles: ['admin', 'manager'] },
    { icon: 'settings', label: 'Settings', route: '/settings', roles: ['admin'] },
  ];

  constructor(
    public auth: AuthService,
    private router: Router,
    private layout: LayoutService
  ) {}

  ngOnInit(): void {
    this.router.events.pipe(
      filter(e => e instanceof NavigationEnd)
    ).subscribe((e: any) => {
      this.activeRoute = e.urlAfterRedirects || e.url;
    });
    this.activeRoute = this.router.url;

    this.sub = this.layout.mobileMenuOpen$.subscribe(open => this.mobileOpen = open);
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  get visibleItems(): NavItem[] {
    return this.navItems.filter(item => {
      if (!item.roles) return true;
      return this.auth.hasRole(...item.roles as any[]);
    });
  }

  isActive(route: string): boolean {
    return this.activeRoute.startsWith(route);
  }

  closeMobile(): void {
    this.layout.closeMobileMenu();
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
