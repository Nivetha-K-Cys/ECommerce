import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';
import { CatalogProduct } from '../models/product';
import { ProductService } from '../services/product.service';
import { errorMessage } from '../services/api';
import { ActiveDirective } from '../shared/active.directive';
import { StatusPipe } from '../shared/status.pipe';
import { Message } from '../shared/message';
@Component({standalone:true,imports:[RouterLink,CurrencyPipe,ActiveDirective,StatusPipe,Message],templateUrl:'./product-listing.html',styleUrl:'../catalog.css'})
export class ProductListing implements OnInit {
 private api=inject(ProductService); items=signal<CatalogProduct[]>([]); error=signal(''); message=signal(''); loading=signal(true);
 ngOnInit(){this.load();}
 load(){this.loading.set(true);this.api.all().subscribe({next:x=>{this.items.set(x);this.loading.set(false);},error:e=>{this.error.set(errorMessage(e));this.loading.set(false);}});}
 remove(id:number){if(!confirm('Delete this product?'))return;this.error.set('');this.message.set('');this.api.remove(id).subscribe({next:()=>{this.message.set('Product deleted.');this.load();},error:e=>this.error.set(errorMessage(e))});}
}
