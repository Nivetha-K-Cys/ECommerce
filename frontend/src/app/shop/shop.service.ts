import { Injectable,inject } from '@angular/core';
import { HttpClient,HttpParams } from '@angular/common/http';
import { API } from '../catalog/services/api';
import { CatalogProduct } from '../catalog/models/product';
import { Category } from '../catalog/models/category';
import { CatalogPage,SearchQuery } from './shop.models';
@Injectable({providedIn:'root'})
export class ShopService {
 private http=inject(HttpClient);
 search(q:SearchQuery){let params=new HttpParams();for(const [key,value] of Object.entries(q)){if(value!==null&&value!=='')params=params.set(key,String(value));}return this.http.get<CatalogPage>(API+'/products/search',{params});}
 categories(){return this.http.get<Category[]>(API+'/categories');}
 details(id:number){return this.http.get<CatalogProduct>(API+'/products/'+id);}
}
