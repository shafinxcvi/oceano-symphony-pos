import { Component, OnInit } from '@angular/core';
import { PaymentService } from '../../core/services/payment.service';
import { DailyReport } from '../../core/models';

@Component({
  selector: 'os-reports',
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.scss'],
})
export class ReportsComponent implements OnInit {
  report: DailyReport | null = null;
  activeTab: 'sales' | 'items' | 'hourly' = 'sales';

  constructor(private paymentService: PaymentService) {}

  ngOnInit(): void {
    this.paymentService.getDailyReport().subscribe(r => this.report = r);
  }

  get barMaxSales(): number {
    if (!this.report) return 1;
    return Math.max(...this.report.hourlyBreakdown.map(h => h.sales));
  }

  barHeight(sales: number): number {
    return (sales / this.barMaxSales) * 100;
  }
}
