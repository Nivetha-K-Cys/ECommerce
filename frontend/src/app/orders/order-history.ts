import { Component,DestroyRef,inject,signal } from '@angular/core';
import { CurrencyPipe,DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Order } from './order.models';import { OrderService } from './order.service';import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[CurrencyPipe,DatePipe,RouterLink],templateUrl:'./order-history.html',styleUrl:'./orders.css'})
export class OrderHistory {orders=signal<Order[]>([]);message=signal('');loading=signal(true);private service=inject(OrderService);private destroy=inject(DestroyRef);constructor(){this.service.history().pipe(takeUntilDestroyed(this.destroy)).subscribe({next:o=>{this.orders.set(o);this.loading.set(false);},error:e=>{this.message.set(errorMessage(e));this.loading.set(false);}});}}
