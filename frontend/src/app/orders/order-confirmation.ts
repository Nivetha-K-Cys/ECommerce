import { Component,DestroyRef,inject,signal } from '@angular/core';
import { ActivatedRoute,RouterLink } from '@angular/router';import { CurrencyPipe } from '@angular/common';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';import { switchMap } from 'rxjs';
import { Order } from './order.models';import { OrderService } from './order.service';import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[RouterLink,CurrencyPipe],templateUrl:'./order-confirmation.html',styleUrl:'./orders.css'})
export class OrderConfirmation {order=signal<Order|null>(null);message=signal('');private service=inject(OrderService);private route=inject(ActivatedRoute);private destroy=inject(DestroyRef);constructor(){this.route.paramMap.pipe(switchMap(p=>this.service.details(Number(p.get('id')))),takeUntilDestroyed(this.destroy)).subscribe({next:o=>this.order.set(o),error:e=>this.message.set(errorMessage(e))});}}
