import { Routes } from '@angular/router';

import { Product } from './product/product';
import { ProductDetails } from './productdetails/productdetails';

export const routes: Routes = [
  { path: '', redirectTo: 'products', pathMatch: 'full' },
  { path: 'products', component: Product },
  { path: 'product-details/:id/:name', component: ProductDetails },
  { path: '**', redirectTo: 'products' }
];