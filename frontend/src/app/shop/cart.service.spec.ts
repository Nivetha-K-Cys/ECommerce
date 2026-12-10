import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting,HttpTestingController } from '@angular/common/http/testing';
import { describe,it,expect,beforeEach,afterEach,vi } from 'vitest';
import { CartService } from './cart.service';import { TokenService } from '../auth/token.service';import { EMPTY_CART } from './shop.models';
const api='http://localhost:5050/api/cart';
describe('Cart HTTP service',()=>{
 beforeEach(()=>{sessionStorage.removeItem('ecommerce.auth');TestBed.configureTestingModule({providers:[provideHttpClient(),provideHttpClientTesting()]});TestBed.inject(TokenService).save({token:'h.'+btoa(JSON.stringify({exp:Math.floor(Date.now()/1000)+500}))+'.s',user:{userId:1,name:'Demo',email:'a@example.test',role:'Customer'}});});
 afterEach(()=>{TestBed.inject(HttpTestingController).verify();sessionStorage.removeItem('ecommerce.auth');});
 it('posts add and receives server total',()=>{const svc=TestBed.inject(CartService),next=vi.fn();svc.add(2,3).subscribe(next);const r=TestBed.inject(HttpTestingController).expectOne(api+'/items');expect(r.request.method).toBe('POST');expect(r.request.body).toEqual({productId:2,quantity:3});r.flush({items:[],itemCount:3,total:75});expect(next).toHaveBeenCalledWith({items:[],itemCount:3,total:75});});
 it('updates quantity',()=>{TestBed.inject(CartService).update(2,4).subscribe();const r=TestBed.inject(HttpTestingController).expectOne(api+'/items/2');expect(r.request.method).toBe('PUT');expect(r.request.body.quantity).toBe(4);r.flush(EMPTY_CART);});
 it('removes item',()=>{TestBed.inject(CartService).remove(2).subscribe();const r=TestBed.inject(HttpTestingController).expectOne(api+'/items/2');expect(r.request.method).toBe('DELETE');r.flush(EMPTY_CART);});
 it('rejects invalid quantities without HTTP',()=>{const error=vi.fn();TestBed.inject(CartService).update(2,0).subscribe({error});expect(error).toHaveBeenCalled();TestBed.inject(HttpTestingController).expectNone(api+'/items/2');});
 it('rejects anonymous add',()=>{TestBed.inject(TokenService).clear();const error=vi.fn();TestBed.inject(CartService).add(2).subscribe({error});expect(error).toHaveBeenCalled();});
 it('surfaces stock errors',()=>{const error=vi.fn();TestBed.inject(CartService).add(2,999).subscribe({error});TestBed.inject(HttpTestingController).expectOne(api+'/items').flush({title:'Insufficient stock'},{status:409,statusText:'Conflict'});expect(error).toHaveBeenCalled();});
});
