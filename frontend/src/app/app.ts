import { Component,inject } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { Header } from './header/header';
import { Navbar } from './navbar/navbar';
import { CartService } from './shop/cart.service';
@Component({selector:'app-root',standalone:true,imports:[RouterOutlet,Header,Navbar,AsyncPipe],template:`<app-header [title]="title" [count]="(count$|async)??0"/><app-navbar/><main><router-outlet/></main><footer>ECommerce • Product catalogue &amp; shopping cart</footer>`})
export class App {title='ECommerce';count$=inject(CartService).count$;}
