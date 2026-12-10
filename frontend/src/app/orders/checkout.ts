import { Component,DestroyRef,inject,signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormArray,FormControl,FormGroup,ReactiveFormsModule,Validators } from '@angular/forms';
import { Router,RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CartService } from '../shop/cart.service';
import { Cart,EMPTY_CART } from '../shop/shop.models';
import { errorMessage } from '../catalog/services/api';
import { OrderService } from './order.service';
import { meaningfulAddress,postalCode } from './checkout.validators';
@Component({standalone:true,imports:[ReactiveFormsModule,RouterLink,CurrencyPipe],templateUrl:'./checkout.html',styleUrl:'./orders.css'})
export class Checkout {
 private cartService=inject(CartService);private orders=inject(OrderService);private router=inject(Router);private destroy=inject(DestroyRef);
 cart=signal<Cart>(EMPTY_CART);message=signal('');busy=signal(false);
 form=new FormGroup({address:new FormControl('',{nonNullable:true,validators:[Validators.required,Validators.maxLength(300),meaningfulAddress]}),city:new FormControl('',{nonNullable:true,validators:[Validators.required,Validators.maxLength(80)]}),postal:new FormControl('',{nonNullable:true,validators:[Validators.required,postalCode]}),paymentMethod:new FormControl('DemoCard',{nonNullable:true,validators:[Validators.required]}),simulateFailure:new FormControl(false,{nonNullable:true}),extra:new FormArray<FormControl<string>>([])});
 get extra(){return this.form.controls.extra;}
 addLine(){if(this.extra.length<2)this.extra.push(new FormControl('',{nonNullable:true,validators:[Validators.maxLength(40)]}));}
 removeLine(i:number){this.extra.removeAt(i);}
 constructor(){this.cartService.cart$.pipe(takeUntilDestroyed(this.destroy)).subscribe(c=>this.cart.set(c));this.cartService.errors$.pipe(takeUntilDestroyed(this.destroy)).subscribe(e=>this.message.set(e));this.cartService.reload();}
 submit(){this.form.markAllAsTouched();if(this.form.invalid||this.busy())return;if(!this.cart().items.length||this.cart().items.some(i=>!i.available)){this.message.set('Cart is empty or contains unavailable items.');return;}const v=this.form.getRawValue();const address=[v.address,v.city,v.postal,...v.extra].map(x=>x.trim()).filter(Boolean).join(', ');if(address.length>500){this.message.set('Delivery address is too long.');return;}this.busy.set(true);this.message.set('');this.orders.checkout({deliveryAddress:address,paymentMethod:v.paymentMethod,simulateFailure:v.simulateFailure}).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:o=>{this.busy.set(false);this.cartService.reload();void this.router.navigate(['/customer/orders',o.orderId,'confirmation']);},error:e=>{this.busy.set(false);this.message.set(errorMessage(e));this.cartService.reload();}});}
}
