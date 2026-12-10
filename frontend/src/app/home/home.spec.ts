import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController,provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { describe,it,expect,vi } from 'vitest';
import { Home } from './home';
const api='http://localhost:5050/api';
describe('Home catalogue',()=>{it('loads health, categories and server search; updates filters and pagination',async()=>{
 await TestBed.configureTestingModule({imports:[Home],providers:[provideRouter([]),provideHttpClient(),provideHttpClientTesting()]}).compileComponents();
 const fixture=TestBed.createComponent(Home);const http=TestBed.inject(HttpTestingController);vi.useFakeTimers();try{
 fixture.detectChanges();http.expectOne(api+'/health').flush({api:'Running',database:'Connected'});http.expectOne(api+'/categories').flush([]);
 await vi.advanceTimersByTimeAsync(210);let req=http.expectOne(r=>r.url===api+'/products/search');expect(req.request.params.get('page')).toBe('1');req.flush({items:[{id:1,name:'Mouse',price:699,stock:10,category:'Electronics'}],total:7,page:1,pageSize:6});fixture.detectChanges();expect(fixture.nativeElement.textContent).toContain('Mouse');expect(fixture.nativeElement.textContent).toContain('SQL Server: Connected');
 fixture.componentInstance.query.keyword='book';fixture.componentInstance.query.categoryId=2;fixture.componentInstance.query.minPrice=100;fixture.componentInstance.query.sort='priceDesc';fixture.componentInstance.apply();await vi.advanceTimersByTimeAsync(210);req=http.expectOne(r=>r.url===api+'/products/search');expect(req.request.params.get('keyword')).toBe('book');expect(req.request.params.get('categoryId')).toBe('2');expect(req.request.params.get('minPrice')).toBe('100');expect(req.request.params.get('sort')).toBe('priceDesc');req.flush({items:[],total:7,page:1,pageSize:6});fixture.componentInstance.move(2);await vi.advanceTimersByTimeAsync(210);req=http.expectOne(r=>r.url===api+'/products/search');expect(req.request.params.get('page')).toBe('2');req.flush({items:[],total:7,page:2,pageSize:6});http.verify();
 }finally{vi.useRealTimers();}
});});
