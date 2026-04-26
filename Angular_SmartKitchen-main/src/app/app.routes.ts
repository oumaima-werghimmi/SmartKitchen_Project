import { Routes } from '@angular/router';
import { Login } from './auth/login/login';
import { Register } from './auth/register/register';
import { Dashbord } from './user/dashbord/dashbord';
import { authGuard } from './auth/auth.guard';
import { AddRecipe } from './user/component/add-recipe/add-recipe';
import { MyRecipes } from './user/component/my-recipes/my-recipes';
import { AddIngredient } from './user/component/add-ingredient/add-ingredient';
import { Inventory } from './user/component/inventory/inventory';
import { ShoppingList } from './user/component/shopping-list/shopping-list';

export const routes: Routes = [
    { path: '', redirectTo: '/login', pathMatch: 'full' },
    { path: 'login', component: Login, canActivate : [authGuard] },
    { path: 'register', component: Register,canActivate : [authGuard] },

    {
        path : 'user',
        canActivate : [authGuard],
        data : {roles : ['USER']},
        children:[
            { path: 'profile', component: Register },
            { path: 'dashboard', component: Dashbord,
                children:[
                { path: 'addrecipe', component: AddRecipe},
                { path: 'myrecipe',component:MyRecipes},
                { path: 'addingrediant',component:AddIngredient},
                { path: 'inventory',component:Inventory},
                { path: 'shopping',component:ShoppingList},
                { path: '', redirectTo: 'myrecipe', pathMatch: 'full' }
            ] },
            
        ]
    }
];
