import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { BehaviorSubject,Subject,of } from 'rxjs';
import { describe,it,expect,vi } from 'vitest';
import { ShoppingCart } from './shopping-cart';import { CartService } from './cart.service';
describe('Shopping cart component',()=>{it('shows server totals and validates, updates and removes items',async()=>{
 const update=vi.fn(()=>of({})),remove=vi.fn(()=>of({}));const data=new BehaviorSubject({items:[{productId:2,name:'Book',price:25,quantity:2,stock:5,available:true,subtotal:50}],itemCount:2,total:50});
 await TestBed.configureTestingModule({imports:[ShoppingCart],providers:[provideRouter([]),{provide:CartService,useValue:{cart$:data,errors$:new Subject(),reload:()=>{},update,remove}}]}).compileComponents();const fixture=TestBed.createComponent(ShoppingCart);fixture.detectChanges();expect(fixture.nativeElement.textContent).toContain('Book');expect(fixture.nativeElement.textContent).toContain('50');fixture.componentInstance.update(2,'0');expect(update).not.toHaveBeenCalled();fixture.componentInstance.update(2,'3');expect(update).toHaveBeenCalledWith(2,3);fixture.componentInstance.remove(2);expect(remove).toHaveBeenCalledWith(2);
});});
