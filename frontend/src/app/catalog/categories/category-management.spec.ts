import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting,HttpTestingController } from '@angular/common/http/testing';
import { describe,it,expect,vi } from 'vitest';
import { CategoryManagement } from './category-management';
import { API } from '../services/api';
describe('CategoryManagement',()=>{it('lists and deletes through API',async()=>{await TestBed.configureTestingModule({imports:[CategoryManagement],providers:[provideRouter([]),provideHttpClient(),provideHttpClientTesting()]}).compileComponents();const f=TestBed.createComponent(CategoryManagement);f.detectChanges();const http=TestBed.inject(HttpTestingController);const item={id:1,name:'Books',description:'',isActive:true};http.expectOne(API+'/categories').flush([item]);f.detectChanges();expect(f.nativeElement.textContent).toContain(item.name);const spy=vi.spyOn(window,'confirm').mockReturnValue(true);try{f.componentInstance.remove(1);const req=http.expectOne(API+'/categories/1');expect(req.request.method).toBe('DELETE');req.flush(null,{status:204,statusText:'No Content'});http.expectOne(API+'/categories').flush([]);f.detectChanges();expect(f.nativeElement.textContent).toContain('deleted');}finally{spy.mockRestore();}http.verify();});});
