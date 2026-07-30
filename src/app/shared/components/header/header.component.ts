import { Component, Input } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import { LayoutService } from '../../../core/services/layout.service';

@Component({
  selector: 'os-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss'],
})
export class HeaderComponent {
  @Input() title = '';
  @Input() sectionNumber = '';
  @Input() showSearch = false;

  currentTime = new Date();

  constructor(public auth: AuthService, private layout: LayoutService) {
    setInterval(() => this.currentTime = new Date(), 60000);
  }

  toggleMobileMenu(): void {
    this.layout.toggleMobileMenu();
  }

  get formattedTime(): string {
    return this.currentTime.toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: false });
  }

  get formattedDate(): string {
    return this.currentTime.toLocaleDateString('en-US', { weekday: 'long', year: 'numeric', month: 'long', day: 'numeric' });
  }
}
