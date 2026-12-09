import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CatalogProduct, ProductInput } from '../models/product';
import { API } from './api';
@Injectable({providedIn:'root'})
export class ProductService {
 private http=inject(HttpClient); private url=API+'/products';
 all() { return this.http.get<CatalogProduct[]>(this.url); }
 get(id:number) { return this.http.get<CatalogProduct>(`${this.url}/${id}`); }
 create(data:ProductInput) { return this.http.post<CatalogProduct>(this.url,data); }
 update(id:number,data:ProductInput) { return this.http.put<CatalogProduct>(`${this.url}/${id}`,data); }
 remove(id:number) { return this.http.delete<void>(`${this.url}/${id}`); }
}
