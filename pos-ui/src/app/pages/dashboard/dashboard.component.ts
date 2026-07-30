import { Component, OnInit } from '@angular/core';
import { TableService } from '../../core/services/table.service';
import { OrderService } from '../../core/services/order.service';
import { PaymentService } from '../../core/services/payment.service';
import { AuthService } from '../../core/services/auth.service';
import { Order } from '../../core/models';

@Component({
  selector: 'os-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
})
export class DashboardComponent implements OnInit {
  tableStats = { total: 0, available: 0, occupied: 0, reserved: 0 };
  activeOrders = 0;
  todaySales = 0;
  avgOrderValue = 0;

  recentOrders: Order[] = [];
  userTopItems: { name: string; count: number; revenue: number }[] = [];
  userOrderCount = 0;
  userTotalSales = 0;

  constructor(
    private tableService: TableService,
    private orderService: OrderService,
    private paymentService: PaymentService,
    public auth: AuthService
  ) {}

  ngOnInit(): void {
    this.tableService.getStats().subscribe(stats => this.tableStats = stats);

    this.orderService.getActiveOrders().subscribe(orders => {
      this.activeOrders = orders.length;
      this.recentOrders = orders.slice(0, 5);
    });

    if (this.canViewSales) {
      this.paymentService.getDailyReport().subscribe(report => {
        this.todaySales = report.totalSales;
        this.avgOrderValue = report.averageOrderValue;
      });
    }

    if (this.currentUser) {
      this.userTopItems = this.orderService.getUserTopItems(this.currentUser.id);
      this.orderService.getOrdersByWaiter(this.currentUser.id).subscribe(orders => {
        this.userOrderCount = orders.length;
        this.userTotalSales = orders.reduce((sum, o) => sum + o.total, 0);
      });
    }
  }

  get canViewSales(): boolean {
    return this.auth.hasRole('admin', 'manager');
  }

  get currentUser() {
    return this.auth.currentUser;
  }

  get tableOccupancyPercent(): number {
    return this.tableStats.total > 0
      ? Math.round((this.tableStats.occupied / this.tableStats.total) * 100)
      : 0;
  }
}
