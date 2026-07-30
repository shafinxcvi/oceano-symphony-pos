import { Component, OnInit } from '@angular/core';
import { OrderService } from '../../core/services/order.service';
import { PaymentService } from '../../core/services/payment.service';
import { Order, PaymentMethod } from '../../core/models';

@Component({
  selector: 'os-payment',
  templateUrl: './payment.component.html',
  styleUrls: ['./payment.component.scss'],
})
export class PaymentComponent implements OnInit {
  orders: Order[] = [];
  selectedOrder: Order | null = null;
  selectedMethod: PaymentMethod = 'card';
  processing = false;
  receipt: any = null;

  paymentMethods: { value: PaymentMethod; icon: string; label: string }[] = [
    { value: 'card', icon: 'credit_card', label: 'CARD' },
    { value: 'cash', icon: 'payments', label: 'CASH' },
    { value: 'qr', icon: 'qr_code', label: 'QR PAY' },
    { value: 'mobile', icon: 'smartphone', label: 'MOBILE' },
  ];

  constructor(
    private orderService: OrderService,
    private paymentService: PaymentService
  ) {}

  ngOnInit(): void {
    this.orderService.orders$.subscribe(orders => {
      this.orders = orders.filter(o => !['completed', 'cancelled'].includes(o.status));
    });
  }

  selectOrder(order: Order): void {
    this.selectedOrder = order;
    this.receipt = null;
  }

  get totalWithTax(): number {
    return this.selectedOrder ? this.selectedOrder.total : 0;
  }

  processPayment(): void {
    if (!this.selectedOrder) return;
    this.processing = true;
    this.paymentService.processPayment(
      this.selectedOrder.id,
      this.totalWithTax,
      this.selectedMethod,
      1
    ).subscribe(payment => {
      this.processing = false;
      this.receipt = payment;
      this.orderService.updateOrderStatus(this.selectedOrder!.id, 'completed');
    });
  }

  closeReceipt(): void {
    this.receipt = null;
    this.selectedOrder = null;
  }
}
