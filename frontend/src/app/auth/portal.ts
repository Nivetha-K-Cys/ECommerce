import { Component, inject, signal, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from './auth.service';
@Component({standalone:true,imports:[RouterLink],template:`<section class="auth-card"><h2>{{auth.user()?.role}} Portal</h2><p>Welcome, {{auth.user()?.name}}</p><p>{{status()}}</p>@if(auth.user()?.role==='Admin'){<p><a routerLink="/admin/dashboard">Dashboard</a></p><p><a routerLink="/admin/inventory">Inventory Management</a></p><p><a routerLink="/admin/categories">Manage Categories</a></p><p><a routerLink="/admin/products">Manage Products</a></p><p><a routerLink="/admin/orders">Manage Orders</a></p>}@else{<p><a routerLink="/">Browse Products</a></p><p><a routerLink="/customer/cart">Shopping Cart</a></p><p><a routerLink="/customer/orders">My Orders</a></p>}</section>`,styleUrl:'./auth.css'})
export class Portal implements OnInit {auth=inject(AuthService);status=signal('Checking account...');ngOnInit(){this.auth.me().subscribe({next:u=>this.status.set('Authenticated as '+u.email),error:()=>this.status.set('Account verification failed. Sign in again.')});}}
@Component({standalone:true,imports:[RouterLink],template:`<section class="auth-card"><h2>Access denied</h2><p>Your account does not have permission for this page.</p><a routerLink="/">Home</a></section>`,styleUrl:'./auth.css'})
export class Forbidden {}
