import { Injectable,inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API } from '../catalog/services/api';
import { Order,CheckoutRequest } from './order.models';
@Injectable({providedIn:'root'})
export class OrderService {
 private http=inject(HttpClient);
 checkout(body:CheckoutRequest){return this.http.post<Order>(API+'/orders/checkout',body);}
 history(){return this.http.get<Order[]>(API+'/orders');}
 details(id:number){return this.http.get<Order>(API+'/orders/'+id);}
 cancel(id:number){return this.http.post<Order>(API+'/orders/'+id+'/cancel',{});}
 adminHistory(){return this.http.get<Order[]>(API+'/admin/orders');}
 advance(id:number,status:string){return this.http.put<Order>(API+'/admin/orders/'+id+'/status',{status});}
}
