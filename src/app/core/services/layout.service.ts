import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class LayoutService {
  private mobileMenuOpen = new BehaviorSubject<boolean>(false);
  mobileMenuOpen$ = this.mobileMenuOpen.asObservable();

  toggleMobileMenu(): void {
    this.mobileMenuOpen.next(!this.mobileMenuOpen.value);
  }

  closeMobileMenu(): void {
    this.mobileMenuOpen.next(false);
  }
}
