import { Component,inject,signal,DestroyRef } from '@angular/core';
import { AsyncPipe,CurrencyPipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { CartService } from './cart.service';import { Cart } from './shop.models';import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[AsyncPipe,CurrencyPipe,RouterLink],templateUrl:'./shopping-cart.html',styleUrl:'./shop.css'})
export class ShoppingCart {
 private service=inject(CartService);private destroy=inject(DestroyRef);cart$=this.service.cart$;message=signal('');busy=signal(false);
 constructor(){this.service.errors$.pipe(takeUntilDestroyed(this.destroy)).subscribe(e=>this.message.set(e));this.service.reload();}
 update(id:number,value:string){const q=Number(value);if(!Number.isSafeInteger(q)||q<1){this.message.set('Quantity must be a positive whole number.');return;}if(!this.busy())this.run(this.service.update(id,q));}
 remove(id:number){if(!this.busy())this.run(this.service.remove(id));}
 private run(request:Observable<Cart>){this.busy.set(true);this.message.set('');request.pipe(takeUntilDestroyed(this.destroy)).subscribe({next:()=>{this.busy.set(false);this.message.set('Cart updated.');},error:e=>{this.busy.set(false);this.message.set(e?.message&&!e?.error?e.message:errorMessage(e));}});}
}
