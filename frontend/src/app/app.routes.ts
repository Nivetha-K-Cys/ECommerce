import { Routes } from '@angular/router';
import { Home } from './home/home';
import { About } from './about/about';
import { authGuard, roleGuard } from './auth/auth.guard';
export const routes:Routes=[
 {path:'',component:Home},{path:'about',component:About},
 {path:'products/:id',loadComponent:()=>import('./shop/shop-details').then(m=>m.ShopDetails)},
 {path:'login',loadComponent:()=>import('./auth/login').then(m=>m.Login)},
 {path:'register',loadComponent:()=>import('./auth/register').then(m=>m.Register)},
 {path:'forbidden',loadComponent:()=>import('./auth/portal').then(m=>m.Forbidden)},
 {path:'customer',canActivate:[authGuard,roleGuard('Customer')],canActivateChild:[roleGuard('Customer')],children:[{path:'',loadComponent:()=>import('./auth/portal').then(m=>m.Portal)},{path:'cart',loadComponent:()=>import('./shop/shopping-cart').then(m=>m.ShoppingCart)},{path:'checkout',loadComponent:()=>import('./orders/checkout').then(m=>m.Checkout)},{path:'orders',loadComponent:()=>import('./orders/order-history').then(m=>m.OrderHistory)},{path:'orders/:id/confirmation',loadComponent:()=>import('./orders/order-confirmation').then(m=>m.OrderConfirmation)},{path:'orders/:id',loadComponent:()=>import('./orders/order-details').then(m=>m.OrderDetails)}]},
 {path:'admin',canActivate:[authGuard,roleGuard('Admin')],canActivateChild:[roleGuard('Admin')],children:[
 {path:'',loadComponent:()=>import('./auth/portal').then(m=>m.Portal)},
{path:'orders',loadComponent:()=>import('./orders/admin-orders').then(m=>m.AdminOrders)},
{path:'dashboard',loadComponent:()=>import('./admin/dashboard').then(m=>m.Dashboard)},
{path:'inventory',loadComponent:()=>import('./admin/inventory').then(m=>m.InventoryPage)},
{path:'categories',loadComponent:()=>import('./catalog/categories/category-management').then(m=>m.CategoryManagement)},
{path:'categories/add',loadComponent:()=>import('./catalog/categories/add-category').then(m=>m.AddCategory)},
{path:'categories/:id/edit',loadComponent:()=>import('./catalog/categories/edit-category').then(m=>m.EditCategory)},
{path:'products',loadComponent:()=>import('./catalog/products/product-listing').then(m=>m.ProductListing)},
{path:'products/add',loadComponent:()=>import('./catalog/products/add-product').then(m=>m.AddProduct)},
{path:'products/:id/edit',loadComponent:()=>import('./catalog/products/edit-product').then(m=>m.EditProduct)},
{path:'products/:id',loadComponent:()=>import('./catalog/products/product-details').then(m=>m.ProductDetails)}
 ]},{path:'**',redirectTo:''}];
