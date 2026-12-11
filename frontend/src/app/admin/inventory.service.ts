import { Injectable,inject,signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { API } from '../catalog/services/api';
import { InventoryItem,StockFilter } from './admin.models';
import { tap } from 'rxjs';
@Injectable({providedIn:'root'}) export class InventoryService {
 private http=inject(HttpClient);private version=signal(0);readonly revision=this.version.asReadonly();
 list(status:StockFilter='all'){return this.http.get<InventoryItem[]>(API+'/admin/inventory',{params:{status}});}
 adjust(id:number,quantity:number){return this.http.post<InventoryItem>(API+'/admin/inventory/'+id+'/adjust',{quantity}).pipe(tap(()=>this.version.update(n=>n+1)));}
}
