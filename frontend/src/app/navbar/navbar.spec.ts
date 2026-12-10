import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { describe,it,expect } from 'vitest';
import { AuthService } from '../auth/auth.service';
import { Navbar } from './navbar';
describe('Navbar',()=>{it('renders navigation links',async()=>{await TestBed.configureTestingModule({imports:[Navbar],providers:[provideRouter([]),{provide:AuthService,useValue:{user:()=>null,logout:()=>{}}}]}).compileComponents();const fixture=TestBed.createComponent(Navbar);fixture.detectChanges();expect(fixture.nativeElement.querySelectorAll('a').length).toBe(4);});});
