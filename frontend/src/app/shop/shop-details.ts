import { Component,inject,signal,DestroyRef } from '@angular/core';
import { AsyncPipe,CurrencyPipe } from '@angular/common';
import { ActivatedRoute,Router,RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { switchMap,catchError,of } from 'rxjs';
import { ShopService } from './shop.service';import { CartService } from './cart.service';import { AuthService } from '../auth/auth.service';import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[AsyncPipe,CurrencyPipe,RouterLink],templateUrl:'./shop-details.html',styleUrl:'./shop.css'})
export class ShopDetails {
 private shop=inject(ShopService);private cart=inject(CartService);private auth=inject(AuthService);private router=inject(Router);private destroy=inject(DestroyRef);message=signal('');busy=signal(false);
 product$=inject(ActivatedRoute).paramMap.pipe(switchMap(p=>this.shop.details(Number(p.get('id'))).pipe(catchError(()=>{this.message.set('Product not found.');return of(null);})))) ;
 add(id:number){if(!this.auth.user()){void this.router.navigateByUrl('/login');return;}if(this.auth.user()?.role!=='Customer'){this.message.set('Shopping cart is for Customers.');return;}if(this.busy())return;this.busy.set(true);this.cart.add(id).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:()=>{this.busy.set(false);this.message.set('Added to your cart.');},error:e=>{this.busy.set(false);this.message.set(errorMessage(e));}});}
}
