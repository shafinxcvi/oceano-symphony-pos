export interface Category {
  id: number;
  name: string;
  sortOrder: number;
  isActive?: boolean;
}

export interface MenuItem {
  id: number;
  name: string;
  description?: string;
  price: number;
  categoryId: number;
  categoryName?: string;
  imageUrl?: string;
  isAvailable: boolean;
  is86d: boolean;
  prepTimeMinutes?: number;
  modifiers?: Modifier[];
  tags?: string[];
}

export interface Modifier {
  id: number;
  name: string;
  required: boolean;
  maxSelections: number;
  options: ModifierOption[];
}

export interface ModifierOption {
  id: number;
  name: string;
  price: number;
}
