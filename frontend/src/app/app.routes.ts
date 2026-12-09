import { Routes } from '@angular/router';
import { Home } from './home/home';
import { About } from './about/about';
export const routes: Routes = [{path:'', component:Home}, {path:'about', component:About}, {path:'admin/categories',loadComponent:()=>import('./catalog/categories/category-management').then(m=>m.CategoryManagement)},
{path:'admin/categories/add',loadComponent:()=>import('./catalog/categories/add-category').then(m=>m.AddCategory)},
{path:'admin/categories/:id/edit',loadComponent:()=>import('./catalog/categories/edit-category').then(m=>m.EditCategory)},
{path:'admin/products',loadComponent:()=>import('./catalog/products/product-listing').then(m=>m.ProductListing)},
{path:'admin/products/add',loadComponent:()=>import('./catalog/products/add-product').then(m=>m.AddProduct)},
{path:'admin/products/:id/edit',loadComponent:()=>import('./catalog/products/edit-product').then(m=>m.EditProduct)},
{path:'admin/products/:id',loadComponent:()=>import('./catalog/products/product-details').then(m=>m.ProductDetails)}, {path:'**', redirectTo:''}];
