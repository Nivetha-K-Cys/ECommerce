import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController,provideHttpClientTesting } from '@angular/common/http/testing';
import { describe,it,expect } from 'vitest';
import { Home } from './home';
describe('Home',()=>{it('loads products and health on initialization and filters products',async()=>{await TestBed.configureTestingModule({imports:[Home],providers:[provideHttpClient(),provideHttpClientTesting()]}).compileComponents();const fixture=TestBed.createComponent(Home);fixture.detectChanges();const http=TestBed.inject(HttpTestingController);http.expectOne('http://localhost:5050/api/health').flush({api:'Running',database:'Connected'});http.expectOne('http://localhost:5050/api/products').flush([{id:1,name:'Mouse',price:699,stock:10,category:'Electronics'}]);fixture.detectChanges();expect(fixture.nativeElement.textContent).toContain('Mouse');expect(fixture.nativeElement.textContent).toContain('SQL Server: Connected');fixture.componentInstance.search='book';expect(fixture.componentInstance.filtered()).toEqual([]);http.verify();});});
