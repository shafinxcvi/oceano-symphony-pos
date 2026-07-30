export type PaymentMethod = 'cash' | 'card' | 'qr' | 'mobile' | 'CreditCard' | 'DebitCard' | 'QRPayment' | 'OnlineBanking' | 'EWallet';
export type PaymentStatus = 'pending' | 'completed' | 'failed' | 'refunded';

export interface Payment {
  id: number;
  orderId: number;
  orderNumber?: string;
  amount: number;
  method: PaymentMethod;
  status: PaymentStatus;
  cashierId?: number;
  processedByName?: string;
  processedAt?: Date;
  completedAt?: Date;
  tipAmount?: number;
  changeAmount?: number;
  receiptNumber?: string;
  referenceNumber?: string;
}

export interface Discount {
  id: number;
  name: string;
  type: 'percentage' | 'fixed';
  value: number;
  minOrderAmount?: number;
  maxUses?: number;
  requiresManagerApproval: boolean;
}

export interface DailyReport {
  date: string;
  totalSales: number;
  totalOrders: number;
  averageOrderValue: number;
  paymentBreakdown: { method: PaymentMethod; count: number; total: number }[];
  topItems: { name: string; count: number; revenue: number }[];
  hourlyBreakdown: { hour: number; orders: number; sales: number }[];
}

export interface DashboardSummary {
  totalTables: number;
  availableTables: number;
  occupiedTables: number;
  pendingOrders: number;
  preparingOrders: number;
  readyOrders: number;
  todaySales: number;
  todayOrders: number;
}
