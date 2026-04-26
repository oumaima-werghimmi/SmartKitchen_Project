import { IngrForRecipe } from './IngredAddRecipe.model';

export interface Recipe {
  id:number;
  title: string;
  description: string;
  imagePath: string;
  preparationTime: number;
  calories: number;
  difficulty: string;
  categories: string;
  cuisine: string;
  instructions: string;
  estimedcost: number;
  ingredients : IngrForRecipe[];   
}