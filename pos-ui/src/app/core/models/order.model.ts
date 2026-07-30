export type OrderStatus = 'pending' | 'confirmed' | 'preparing' | 'ready' | 'completed' | 'cancelled';
export type TicketStation = 'kitchen' | 'bar' | 'juice_bar' | 'grill_station' | 'pastry_station';

export interface Order {
  id: number;
  orderNumber?: string;
  tableId: number;
  tableNumber?: number;
  tableName?: string;
  waiterId?: number;
  createdByUserId?: number;
  createdByName?: string;
  status: OrderStatus;
  items: OrderItem[];
  subtotal: number;
  tax: number;
  total: number;
  discountAmount?: number;
  guestCount?: number;
  createdAt: Date;
  updatedAt?: Date;
  confirmedAt?: Date;
  completedAt?: Date;
  specialInstructions?: string;
}

export interface OrderItem {
  id: number;
  menuItemId: number;
  name: string;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  status: OrderStatus | string;
  station?: TicketStation;
  modifiers: SelectedModifier[];
  specialInstructions?: string;
  cancellationReason?: string;
}

export interface SelectedModifier {
  modifierName: string;
  optionName: string;
  price: number;
}

export interface KitchenTicket {
  id: number;
  orderId: number;
  orderNumber?: string;
  tableNumber?: number;
  station: TicketStation;
  items: KitchenTicketItem[];
  status: 'new' | 'in_progress' | 'ready' | 'Pending' | 'Preparing' | 'Ready' | 'Completed';
  createdAt: Date;
  startedAt?: Date;
  completedAt?: Date;
  priority: 'normal' | 'urgent';
  elapsedMinutes: number;
  isFlagged?: boolean;
  flagColor?: string;
}

export interface KitchenTicketItem {
  id: number;
  orderItemId?: number;
  name: string;
  quantity: number;
  modifiers: string[];
  specialInstructions?: string;
  status: 'pending' | 'in_progress' | 'completed' | 'Pending' | 'Preparing' | 'Ready';
}
