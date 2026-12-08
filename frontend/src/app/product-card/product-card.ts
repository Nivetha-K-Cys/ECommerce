import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
export interface Product { id:number; name:string; price:number; stock:number; category:string; }
@Component({selector:'app-product-card', standalone:true, imports:[CurrencyPipe], template:`<article class="product"><small>{{product.category}}</small><h3>{{product.name}}</h3><p class="price">{{product.price | currency:'INR':'symbol':'1.0-0'}}</p><p>{{product.stock}} in stock</p><button [disabled]="product.stock === 0" (click)="added.emit(product)">Add to demo cart</button></article>`})
export class ProductCard { @Input({required:true}) product!:Product; @Output() added = new EventEmitter<Product>(); }
