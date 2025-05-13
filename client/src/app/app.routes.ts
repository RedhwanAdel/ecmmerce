import { Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { ShopComponent } from './features/shop/shop.component';
import { ProductDetaisComponent } from './features/shop/product-detais/product-detais.component';

export const routes: Routes = [
    { path: '', component: HomeComponent },
    { path: 'shop', component: ShopComponent },
    { path: 'shop/:id', component: ProductDetaisComponent },
    { path: '**', redirectTo: '', pathMatch: 'full' }
];
