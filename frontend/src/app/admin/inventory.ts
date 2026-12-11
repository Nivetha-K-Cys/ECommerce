import { ChangeDetectionStrategy,Component,computed,effect,inject,signal,DestroyRef } from '@angular/core';
import { DatePipe } from '@angular/common';import { FormControl,ReactiveFormsModule,Validators } from '@angular/forms';import { RouterLink } from '@angular/router';import { takeUntilDestroyed } from '@angular/core/rxjs-interop';import { InventoryService } from './inventory.service';import { InventoryItem,StockFilter } from './admin.models';import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[ReactiveFormsModule,DatePipe,RouterLink],templateUrl:'./inventory.html',styleUrl:'./admin.css',changeDetection:ChangeDetectionStrategy.OnPush})
export class InventoryPage {
 private api=inject(InventoryService);private destroy=inject(DestroyRef);items=signal<InventoryItem[]>([]);filter=signal<StockFilter>('all');error=signal('');message=signal('');busy=signal(false);loading=signal(false);selected=signal<InventoryItem|null>(null);refresh=signal(0);
 quantity=new FormControl<number|null>(null,[Validators.required,c=>Number.isInteger(c.value)&&c.value!==0&&Math.abs(c.value)<=2147483647?null:{adjustment:true}]);
 low=computed(()=>this.items().filter(x=>x.availableStock>0&&x.availableStock<=x.reorderLevel).length);out=computed(()=>this.items().filter(x=>x.availableStock===0).length);
 constructor(){effect(onCleanup=>{const f=this.filter();this.refresh();this.api.revision();this.loading.set(true);const sub=this.api.list(f).subscribe({next:r=>{this.items.set(r);this.loading.set(false);},error:e=>{this.error.set(errorMessage(e));this.loading.set(false);}});onCleanup(()=>sub.unsubscribe());});}
 reload(){this.refresh.update(n=>n+1);}
 choose(i:InventoryItem){this.selected.set(i);this.quantity.reset();this.message.set('');this.error.set('');}
 adjust(){const i=this.selected(),q=this.quantity.value;if(!i||this.quantity.invalid||q===null||this.busy())return;this.busy.set(true);this.error.set('');this.message.set('');this.api.adjust(i.productId,q).pipe(takeUntilDestroyed(this.destroy)).subscribe({next:r=>{this.message.set('Stock updated to '+r.availableStock);this.selected.set(null);this.quantity.reset();this.busy.set(false);},error:e=>{this.error.set(errorMessage(e));this.busy.set(false);}});}
}
