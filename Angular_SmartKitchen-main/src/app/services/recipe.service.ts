import { inject, Injectable } from "@angular/core";
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from "rxjs";
import { Recipe } from "../models/recipe.model";
import { Ingredient } from "../models/ingrediant.model";
import { RecipeWithMissing } from "../models/RecipeWithMissing.model";

@Injectable({
    providedIn : "root"
})

export class RecipeService{

    private readonly ApiKey = "http://localhost:5555/api/recipe";
    private http = inject(HttpClient);

    getRecipeById(id: number): Observable<Recipe>{
        return this.http.get<Recipe>(`${this.ApiKey}/getrecipe/${id}`);
    }

    getRecipes(filter : any): Observable<RecipeWithMissing[]>{
        let params = new HttpParams();

        if (filter.Title){
            params = params.set('title', filter.Title)
        }

        if (filter.Category){
            params = params.set('category', filter.Category)
        }

        if (filter.Cuisine){
            params = params.set('cuisine', filter.Cuisine)
        }

        if (filter.Difficulty){
            params = params.set('difficulty', filter.Difficulty)
        }

        if (filter.MaxCalories){
            params = params.set('maxCalories', filter.MaxCalories)
        }

        if (filter.MaxPreparationTime){
            params = params.set('maxPreparationTime', filter.MaxPreparationTime)
        }


        return this.http.get<RecipeWithMissing[]>(`${this.ApiKey}/getallrecipebyfilter`,{params});
    }

    createRecipe(recipe: any): Observable<any>{
        return this.http.post<string>(`${this.ApiKey}/saverecipe`, recipe);
    }

    getAllIngrediants(search: string): Observable<Ingredient[]>{
        let params = new HttpParams();
        if (search){
            params = params.set("search",search);
        }
        return this.http.get<Ingredient[]>(`${this.ApiKey}/getallingrediants`,{params});
    }

}


