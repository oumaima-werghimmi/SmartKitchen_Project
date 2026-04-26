export interface ShoppingItem {
  id: number;
  name: string;
  quantity: number;
  unit: string;
  category: string;
  checked: boolean;
  price?: number;
  store?: string;
  urgent: boolean;
  icon: string;
  color: string;
}

export interface Store {
  id: string;
  name: string;
  icon: string;
  color: string;
}