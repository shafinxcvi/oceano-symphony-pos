export type TableStatus = 'available' | 'occupied' | 'reserved' | 'cleaning' | 'out_of_service' | 'payment_in_progress';

export interface RestaurantTable {
  id: number;
  number: number;
  name: string;
  section: string;
  area?: string;
  capacity: number;
  guestCount: number;
  status: TableStatus;
  occupiedAt?: Date;
  seatedAt?: Date;
  runningBillTotal?: number;
}
