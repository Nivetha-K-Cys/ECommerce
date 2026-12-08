import { TestBed } from '@angular/core/testing';
import { describe,it,expect,vi } from 'vitest';
import { ProductCard } from './product-card';
describe('ProductCard',()=>{it('emits the selected product',async()=>{await TestBed.configureTestingModule({imports:[ProductCard]}).compileComponents();const fixture=TestBed.createComponent(ProductCard);const p={id:1,name:'Mouse',price:699,stock:10,category:'Electronics'};fixture.componentRef.setInput('product',p);const handler=vi.fn();fixture.componentInstance.added.subscribe(handler);fixture.detectChanges();fixture.nativeElement.querySelector('button').click();expect(handler).toHaveBeenCalledWith(p);});});
