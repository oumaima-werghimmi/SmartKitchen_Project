import { IngrediantDTOs } from "./IngrediantDTOs.model";

export interface InventoryItem {
  id: number,
  userId : number,
  status : string,
  unit: string;
  stockIngredient : IngrediantDTOs[]
}