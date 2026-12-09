import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting,HttpTestingController } from '@angular/common/http/testing';
import { describe,it,expect,vi } from 'vitest';
import { ProductListing } from './product-listing';
import { API } from '../services/api';
describe('ProductListing',()=>{it('lists and deletes through API',async()=>{await TestBed.configureTestingModule({imports:[ProductListing],providers:[provideRouter([]),provideHttpClient(),provideHttpClientTesting()]}).compileComponents();const f=TestBed.createComponent(ProductListing);f.detectChanges();const http=TestBed.inject(HttpTestingController);const item={id:1,name:'Mouse',description:'',price:10,stock:2,categoryId:1,category:'Books',isActive:true};http.expectOne(API+'/products').flush([item]);f.detectChanges();expect(f.nativeElement.textContent).toContain(item.name);const spy=vi.spyOn(window,'confirm').mockReturnValue(true);try{f.componentInstance.remove(1);const req=http.expectOne(API+'/products/1');expect(req.request.method).toBe('DELETE');req.flush(null,{status:204,statusText:'No Content'});http.expectOne(API+'/products').flush([]);f.detectChanges();expect(f.nativeElement.textContent).toContain('deleted');}finally{spy.mockRestore();}http.verify();});});
