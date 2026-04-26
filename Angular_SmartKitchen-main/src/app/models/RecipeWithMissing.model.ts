import { IngrForRecipe } from './IngredAddRecipe.model';

export interface RecipeWithMissing {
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
  createdAt: Date;
  matched: number;
  missing: IngrForRecipe[],
  total: number;
  match: number;
  ingredients : IngrForRecipe[],

}