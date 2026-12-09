import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';
import { ProductService } from '../services/product.service';
import { CatalogProduct } from '../models/product';
import { errorMessage } from '../services/api';
import { StatusPipe } from '../shared/status.pipe';
import { Message } from '../shared/message';
@Component({standalone:true,imports:[RouterLink,CurrencyPipe,StatusPipe,Message],templateUrl:'./product-details.html',styleUrl:'../catalog.css'})
export class ProductDetails implements OnInit { private api=inject(ProductService);private route=inject(ActivatedRoute);item=signal<CatalogProduct|null>(null);error=signal('');ngOnInit(){this.api.get(Number(this.route.snapshot.paramMap.get('id'))).subscribe({next:x=>this.item.set(x),error:e=>this.error.set(errorMessage(e))});} }
