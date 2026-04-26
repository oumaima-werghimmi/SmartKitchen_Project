
import { ShopIngreOutPut } from "./shopIngreOutput.model";

export interface ShopDto{
    id: number,
    username: string,
    ingrediants: ShopIngreOutPut[]
}