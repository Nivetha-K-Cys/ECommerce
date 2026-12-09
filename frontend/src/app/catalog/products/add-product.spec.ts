import { TestBed } from '@angular/core/testing';
import { provideRouter,ActivatedRoute,convertToParamMap,Router } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting,HttpTestingController } from '@angular/common/http/testing';
import { By } from '@angular/platform-browser';
import { describe,it,expect,vi } from 'vitest';
import { AddProduct } from './add-product';
import { ProductForm } from './product-form';
import { API } from '../services/api';
describe('AddProduct',()=>{it('validates and submits form',async()=>{await TestBed.configureTestingModule({imports:[AddProduct],providers:[provideRouter([]),provideHttpClient(),provideHttpClientTesting()]}).compileComponents();vi.spyOn(TestBed.inject(ActivatedRoute).snapshot,'paramMap','get').mockReturnValue(convertToParamMap({id:'1'}));vi.spyOn(TestBed.inject(Router),'navigateByUrl').mockResolvedValue(true);const f=TestBed.createComponent(AddProduct);f.detectChanges();const http=TestBed.inject(HttpTestingController);const item={id:1,name:'Mouse',description:'',price:10,stock:2,categoryId:1,category:'Books',isActive:true};
http.expectOne(API+'/categories').flush([{id:1,name:'Books',description:'',isActive:true}]);

f.detectChanges();const form=f.debugElement.query(By.directive(ProductForm)).componentInstance as ProductForm;form.form.controls.name.setValue('');form.save();http.expectNone(r=>r.method==='POST'||r.method==='PUT');form.form.patchValue(item);form.save();const req=http.expectOne(API+'/products');expect(req.request.method).toBe('POST');expect(req.request.body.name).toBe(item.name);req.flush(item);http.verify();});});
