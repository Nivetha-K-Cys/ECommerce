import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from './header/header';
import { Navbar } from './navbar/navbar';
@Component({selector:'app-root', standalone:true, imports:[RouterOutlet,Header,Navbar], template:`<app-header [title]="title" [count]="cartCount()"/><app-navbar/><main><router-outlet (activate)="onActivate($event)"/></main><footer>ECommerce • Day 1 foundation</footer>`})
export class App {
  title = 'ECommerce'; cartCount = signal(0);
  onActivate(component: unknown) {
    if (component && typeof component === 'object' && 'added' in component) {
      const home = component as { added: { subscribe: (fn: () => void) => unknown } };
      home.added.subscribe(() => this.cartCount.update(n => n + 1));
    }
  }
}
