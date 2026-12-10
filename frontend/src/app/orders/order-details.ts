import { Component,DestroyRef,inject,signal } from '@angular/core';
import { CurrencyPipe,DatePipe } from '@angular/common';
import { ActivatedRoute,RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { switchMap } from 'rxjs';
import { Order } from './order.models';import { OrderService } from './order.service';import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[CurrencyPipe,DatePipe,RouterLink],templateUrl:'./order-details.html',styleUrl:'./orders.css'})
export class OrderDetails {order=signal<Order|null>(null);message=signal('');busy=signal(false);private service=inject(OrderService);private route=inject(ActivatedRoute);private destroy=inject(DestroyRef);constructor(){this.route.paramMap.pipe(switchMap(p=>this.service.details(Number(p.get('id')))),takeUntilDestroyed(this.destroy)).subscribe({next:o=>this.order.set(o),error:e=>this.message.set(errorMessage(e))});}cancel(){const o=this.order();if(!o||o.orderStatus!=='Placed'||this.busy())return;this.busy.set(true);this.message.set('');this.service.cancel(o.orderId).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:r=>{this.order.set(r);this.busy.set(false);this.message.set('Order cancelled. Simulated payment refunded.');},error:e=>{this.message.set(errorMessage(e));this.busy.set(false);}});}}
