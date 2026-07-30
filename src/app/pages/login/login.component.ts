import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'os-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss'],
})
export class LoginComponent {
  pin = '';
  error = false;
  loading = false;

  numpadKeys = [1, 2, 3, 4, 5, 6, 7, 8, 9, '', 0, 'del'];

  constructor(private auth: AuthService, private router: Router) {}

  get pinDots(): boolean[] {
    return Array.from({ length: 4 }, (_, i) => i < this.pin.length);
  }

  pressKey(key: number | string): void {
    if (key === '' || this.loading) return;

    if (key === 'del') {
      this.pin = this.pin.slice(0, -1);
      this.error = false;
    } else if (this.pin.length < 4) {
      this.pin += key.toString();
      this.error = false;

      if (this.pin.length === 4) {
        this.authenticate();
      }
    }
  }

  authenticate(): void {
    this.loading = true;
    this.auth.login(this.pin).subscribe(result => {
      this.loading = false;
      if (result) {
        this.router.navigate(['/dashboard']);
      } else {
        this.error = true;
        this.pin = '';
      }
    });
  }

  onKeydown(event: KeyboardEvent): void {
    if (event.key >= '0' && event.key <= '9') {
      this.pressKey(parseInt(event.key, 10));
    } else if (event.key === 'Backspace') {
      this.pressKey('del');
    }
  }
}
