import { TestBed } from '@angular/core/testing';
import { HttpClient,provideHttpClient,withInterceptors } from '@angular/common/http';
import { HttpTestingController,provideHttpClientTesting } from '@angular/common/http/testing';
import { beforeEach,afterEach,describe,it,expect } from 'vitest';
import { RequestState,requestStateInterceptor } from './request-state';
import { API } from '../catalog/services/api';
describe('Day 7 application request state',()=>{
 beforeEach(()=>TestBed.configureTestingModule({providers:[provideHttpClient(withInterceptors([requestStateInterceptor])),provideHttpClientTesting()]}));
 afterEach(()=>TestBed.inject(HttpTestingController).verify());
 it('keeps loading until all requests finish',()=>{const h=TestBed.inject(HttpClient),m=TestBed.inject(HttpTestingController),s=TestBed.inject(RequestState);h.get(API+'/products').subscribe();h.get(API+'/categories').subscribe();expect(s.loading()).toBe(true);m.expectOne(API+'/products').flush([]);expect(s.loading()).toBe(true);m.expectOne(API+'/categories').flush([]);expect(s.loading()).toBe(false);});
 it('handles API failure and clears loading',()=>{const h=TestBed.inject(HttpClient),m=TestBed.inject(HttpTestingController),s=TestBed.inject(RequestState);h.get(API+'/products').subscribe({error:()=>{}});m.expectOne(API+'/products').flush({}, {status:500,statusText:'Server error'});expect(s.loading()).toBe(false);expect(s.error()).toContain('server');s.dismiss();expect(s.error()).toBe('');});
 it('does not hide local validation errors or count external requests',()=>{const h=TestBed.inject(HttpClient),m=TestBed.inject(HttpTestingController),s=TestBed.inject(RequestState);h.get(API+'/products').subscribe({error:()=>{}});m.expectOne(API+'/products').flush({}, {status:400,statusText:'Bad Request'});expect(s.error()).toBe('');h.get('https://example.test').subscribe();expect(s.loading()).toBe(false);m.expectOne('https://example.test').flush({});});
 it('clears loading on cancellation',()=>{const h=TestBed.inject(HttpClient),m=TestBed.inject(HttpTestingController),s=TestBed.inject(RequestState);const sub=h.get(API+'/products').subscribe();const req=m.expectOne(API+'/products');sub.unsubscribe();expect(req.cancelled).toBe(true);expect(s.loading()).toBe(false);});
});
