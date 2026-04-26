import { HttpClient, HttpParams } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { InventoryItem } from "../models/inventory.model";

@Injectable({
    providedIn : "root"
})

export class InventoryService{

    private readonly API_KEY = "http://localhost:5555/api/stock";
    private http = inject(HttpClient);

    //Get Stock Api
    getStock(search: string) : Observable<InventoryItem>{
        let params = new HttpParams();
        if (search){
            params = params.set('search',search);
        }

        return this.http.get<InventoryItem>(`${this.API_KEY}/getstock`,{params});
    }

    addToStock(data:any): Observable<any>{
        return this.http.post<{message: boolean}>(`${this.API_KEY}/addstock`,data);
    }

    addOne(IngrediantId: number, data:any ): Observable<any>{
        return this.http.patch(`${this.API_KEY}/addoneingrediant/${IngrediantId}`,data);
    }




}

