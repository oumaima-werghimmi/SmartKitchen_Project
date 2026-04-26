export interface StatCard {
   id: string;
  title: string;
  value: number | string;
  icon: string;
  color: string;
  gradient: string;
  trend?: number;
  trendDirection?: 'up' | 'down';
  subtitle?: string;
  chart?: number[];
}

export interface Recipe {
  id: number;
  name: string;
  image: string;
  prepTime: number;
  difficulty: 'Facile' | 'Moyen' | 'Difficile';
  category: string;
  isFavorite: boolean;
}

export interface InventoryItem {
  id: number;
  name: string;
  quantity: number;
  unit: string;
  expiryDate?: Date;
  status: 'good' | 'expiring' | 'expired' | 'low';
}

export interface ShoppingItem {
  id: number;
  name: string;
  quantity: number;
  unit: string;
  checked: boolean;
  category: string;
}

export interface Meal {
  id: number;
  day: string;
  breakfast?: Recipe;
  lunch?: Recipe;
  dinner?: Recipe;
  snacks?: string[];
}
