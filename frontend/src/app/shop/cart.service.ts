import { Injectable,inject,computed } from '@angular/core';
import { toObservable } from '@angular/core/rxjs-interop';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject,Subject,combineLatest,of,throwError,catchError,distinctUntilChanged,map,switchMap,startWith,shareReplay,mergeMap,filter } from 'rxjs';
import { API,errorMessage } from '../catalog/services/api';
import { TokenService } from '../auth/token.service';
import { Cart,EMPTY_CART } from './shop.models';
@Injectable({providedIn:'root'})
export class CartService {
 private http=inject(HttpClient);private tokens=inject(TokenService);
 private refresh=new BehaviorSubject<number>(0);private changed=new Subject<string>();
 private identity=toObservable(computed(()=>{const a=this.tokens.current();return a?.user.role==='Customer'?a.token:null;})).pipe(distinctUntilChanged());
 readonly errors$=new Subject<string>();
 private identityToken(){const a=this.tokens.current();return a?.user.role==='Customer'?a.token:null;}
 readonly cart$=this.identity.pipe(switchMap(token=>token?combineLatest([this.refresh,this.changed.pipe(filter(t=>t===token),startWith(token))]).pipe(switchMap(()=>this.http.get<Cart>(API+'/cart').pipe(catchError(e=>{this.errors$.next(errorMessage(e));return of(EMPTY_CART);}))),startWith(EMPTY_CART)):of(EMPTY_CART)),shareReplay({bufferSize:1,refCount:true}));
 readonly count$=this.cart$.pipe(map(c=>c.itemCount),distinctUntilChanged());
 reload(){this.refresh.next(this.refresh.value+1);}
 private change(request:()=>import('rxjs').Observable<Cart>){const token=this.identityToken();if(!token)return throwError(()=>new Error('Customer login required.'));return request().pipe(mergeMap(cart=>{if(this.identityToken()===token)this.changed.next(token);return of(cart);}));}
 private valid(q:number){return Number.isSafeInteger(q)&&q>0;}
 add(productId:number,quantity=1){return this.valid(quantity)?this.change(()=>this.http.post<Cart>(API+'/cart/items',{productId,quantity})):throwError(()=>new Error('Quantity must be a positive whole number.'));}
 update(productId:number,quantity:number){return this.valid(quantity)?this.change(()=>this.http.put<Cart>(API+'/cart/items/'+productId,{quantity})):throwError(()=>new Error('Quantity must be a positive whole number.'));}
 remove(productId:number){return this.change(()=>this.http.delete<Cart>(API+'/cart/items/'+productId));}
}
