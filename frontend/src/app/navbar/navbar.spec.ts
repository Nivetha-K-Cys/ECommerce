import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { describe,it,expect } from 'vitest';
import { Navbar } from './navbar';
describe('Navbar',()=>{it('renders navigation links',async()=>{await TestBed.configureTestingModule({imports:[Navbar],providers:[provideRouter([])]}).compileComponents();const fixture=TestBed.createComponent(Navbar);fixture.detectChanges();expect(fixture.nativeElement.querySelectorAll('a').length).toBe(4);});});
