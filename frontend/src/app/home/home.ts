import { Component,inject,signal,OnInit,DestroyRef } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { Router,RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { BehaviorSubject,of,catchError,switchMap,debounceTime,tap } from 'rxjs';
import { Product,ProductCard } from '../product-card/product-card';
import { ShopService } from '../shop/shop.service';
import { CartService } from '../shop/cart.service';
import { AuthService } from '../auth/auth.service';
import { INITIAL_QUERY,SearchQuery } from '../shop/shop.models';
import { API,errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[FormsModule,ProductCard,AsyncPipe,RouterLink],templateUrl:'./home.html',styleUrl:'../shop/shop.css'})
export class Home implements OnInit {
 private http=inject(HttpClient);private shop=inject(ShopService);private cart=inject(CartService);private router=inject(Router);private destroy=inject(DestroyRef);auth=inject(AuthService);
 status=signal('Checking API and database...');error=signal('');message=signal('');busy=signal(false);query:SearchQuery={...INITIAL_QUERY};
 private queryState=new BehaviorSubject<SearchQuery>({...INITIAL_QUERY});
 categories$=this.shop.categories().pipe(catchError(()=>of([])));
 page$=this.queryState.pipe(debounceTime(200),tap(()=>this.error.set('')),switchMap(q=>this.shop.search(q).pipe(catchError(e=>{this.error.set(errorMessage(e));return of({items:[],total:0,page:q.page,pageSize:q.pageSize});}))));
 ngOnInit(){this.http.get<{api:string;database:string}>(API+'/health').pipe(takeUntilDestroyed(this.destroy)).subscribe({next:r=>this.status.set(`API: ${r.api} | SQL Server: ${r.database}`),error:()=>this.status.set('API or database unavailable')});}
 apply(){this.query.page=1;this.queryState.next({...this.query});}
 move(page:number){if(page<1)return;this.query.page=page;this.queryState.next({...this.query});}
 add(product:Product){if(!this.auth.user()){void this.router.navigateByUrl('/login');return;}if(this.auth.user()?.role!=='Customer'){this.message.set('Shopping cart is for Customers.');return;}if(this.busy())return;this.busy.set(true);this.message.set('');this.cart.add(product.id).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:()=>{this.busy.set(false);this.message.set('Added to your cart.');},error:e=>{this.busy.set(false);this.message.set(e?.message&&!e?.error?e.message:errorMessage(e));}});}
}
