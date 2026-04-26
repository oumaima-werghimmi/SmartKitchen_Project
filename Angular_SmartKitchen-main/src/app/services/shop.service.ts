import { Injectable, inject } from "@angular/core";
import { HttpClient } from '@angular/common/http';
import { ShopIngredients } from "../models/shopIngredInsertions.model";
import { Observable } from "rxjs";
import { ShopDto } from "../models/ShopDTOs.model";

@Injectable({
    providedIn : "root"
})

export class ShopService{

    private readonly ApiKey = "http://localhost:5555/api/shop";
    private http = inject(HttpClient);


    addIngredientToShop(ingredient: ShopIngredients[]): Observable<any>{
        return this.http.post(`${this.ApiKey}/addingrediant`,ingredient);
    }

    getAll():Observable<ShopDto[]>{
        return this.http.get<ShopDto[]>(`${this.ApiKey}/getallshopitem`);
    }

}