import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Category, CategoryInput } from '../models/category';
import { API } from './api';
@Injectable({providedIn:'root'})
export class CategoryService {
 private http=inject(HttpClient); private url=API+'/categories';
 all() { return this.http.get<Category[]>(this.url); }
 get(id:number) { return this.http.get<Category>(`${this.url}/${id}`); }
 create(data:CategoryInput) { return this.http.post<Category>(this.url,data); }
 update(id:number,data:CategoryInput) { return this.http.put<Category>(`${this.url}/${id}`,data); }
 remove(id:number) { return this.http.delete<void>(`${this.url}/${id}`); }
}
