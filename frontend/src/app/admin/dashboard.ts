import { ChangeDetectionStrategy,Component,computed,inject,signal,OnInit,DestroyRef } from '@angular/core';
import { CurrencyPipe } from '@angular/common';import { RouterLink } from '@angular/router';import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DashboardService } from './dashboard.service';import { DashboardSummary } from './admin.models';import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[CurrencyPipe,RouterLink],templateUrl:'./dashboard.html',styleUrl:'./admin.css',changeDetection:ChangeDetectionStrategy.OnPush})
export class Dashboard implements OnInit {
 private api=inject(DashboardService);private destroy=inject(DestroyRef);data=signal<DashboardSummary|null>(null);error=signal('');loading=signal(false);
 cards=computed(()=>{const d=this.data();return d?[{label:'Total sales',value:d.totalSales,money:true},{label:'Orders',value:d.totalOrders,money:false},{label:'Products',value:d.totalProducts,money:false},{label:'Customers',value:d.totalCustomers,money:false}]:[];});
 ngOnInit(){this.load();}load(){this.loading.set(true);this.error.set('');this.api.summary().pipe(takeUntilDestroyed(this.destroy)).subscribe({next:d=>{this.data.set(d);this.loading.set(false);},error:e=>{this.error.set(errorMessage(e));this.loading.set(false);}});}
}
