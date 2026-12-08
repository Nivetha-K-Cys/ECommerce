import { TestBed } from '@angular/core/testing';
import { describe,it,expect } from 'vitest';
import { Header } from './header';
describe('Header',()=>{it('renders title and cart count',async()=>{await TestBed.configureTestingModule({imports:[Header]}).compileComponents();const fixture=TestBed.createComponent(Header);fixture.componentRef.setInput('title','ECommerce');fixture.componentRef.setInput('count',2);fixture.detectChanges();expect(fixture.nativeElement.textContent).toContain('ECommerce');expect(fixture.nativeElement.textContent).toContain('Cart: 2');});});
