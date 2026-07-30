export type UserRole = 'admin' | 'manager' | 'cashier' | 'waiter' | 'kitchen' | 'bartender' | 'juice_bar';

export interface User {
  id: number;
  name: string;
  pin?: string;
  role: UserRole;
  avatar?: string;
  active: boolean;
}

export interface AuthSession {
  user: User;
  token: string;
  loginTime: Date;
  expiresAt: Date;
}

export interface AuthLoginResponse {
  userId: number;
  fullName: string;
  role: string;
  token: string;
  expiresAt: string;
}
