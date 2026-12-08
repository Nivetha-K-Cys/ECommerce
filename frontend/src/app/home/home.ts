import { Component, EventEmitter, inject, OnInit, Output, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Product, ProductCard } from '../product-card/product-card';
@Component({standalone:true, imports:[FormsModule,ProductCard], template:`
<section class="hero"><small>DAY 1 / STORE FOUNDATION</small><h2>Discover our products.</h2><p>Live products from SQL Server through the .NET API.</p><span class="status">{{status()}}</span></section>
<section class="catalog"><div class="section-title"><h2>Products</h2><input [(ngModel)]="search" placeholder="Search products" aria-label="Search products"></div>
@if(error()){<p role="alert">{{error()}}</p>}
<div class="products">@for(p of filtered(); track p.id){<app-product-card [product]="p" (added)="added.emit($event)"/>} @empty {<p>No matching products.</p>}</div></section>`})
export class Home implements OnInit {
  private http = inject(HttpClient);
  private base = 'http://localhost:5050/api';
  products = signal<Product[]>([]); status = signal('Checking API and database...'); error = signal(''); search = '';
  @Output() added = new EventEmitter<Product>();
  ngOnInit() {
    this.http.get<{api:string;database:string}>(`${this.base}/health`).subscribe({next:r=>this.status.set(`API: ${r.api} | SQL Server: ${r.database}`), error:()=>this.status.set('API or database unavailable')});
    this.http.get<Product[]>(`${this.base}/products`).subscribe({next:p=>this.products.set(p),error:()=>this.error.set('Cannot load products. Check API and SQL Server.')});
  }
  filtered() { return this.products().filter(p=>`${p.name} ${p.category}`.toLowerCase().includes(this.search.toLowerCase())); }
}
