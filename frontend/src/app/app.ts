import { Component,inject } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { Header } from './header/header';
import { Navbar } from './navbar/navbar';
import { RequestState } from './quality/request-state';
import { CartService } from './shop/cart.service';
@Component({selector:'app-root',standalone:true,imports:[RouterOutlet,Header,Navbar,AsyncPipe],styleUrl:'./quality/quality.css',template:`<a class="skip-link" href="#main-content">Skip to content</a><app-header [title]="title" [count]="(count$|async)??0"/><app-navbar/><main id="main-content" tabindex="-1" [attr.aria-busy]="requests.loading()">@if(requests.loading()){<p class="quality-loading" role="status">Loading…</p>}@if(requests.error()){<div class="quality-error" role="alert">{{requests.error()}} <button type="button" (click)="requests.dismiss()">Dismiss</button></div>}<router-outlet/></main><footer>ECommerce • Online store</footer>`})
export class App {requests=inject(RequestState);title='ECommerce';count$=inject(CartService).count$;}
