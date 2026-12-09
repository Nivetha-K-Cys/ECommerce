import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Category } from '../models/category';
import { CategoryService } from '../services/category.service';
import { errorMessage } from '../services/api';
import { ActiveDirective } from '../shared/active.directive';
import { StatusPipe } from '../shared/status.pipe';
import { Message } from '../shared/message';
@Component({standalone:true,imports:[RouterLink,ActiveDirective,StatusPipe,Message],templateUrl:'./category-management.html',styleUrl:'../catalog.css'})
export class CategoryManagement implements OnInit {
 private api=inject(CategoryService); items=signal<Category[]>([]); error=signal(''); message=signal(''); loading=signal(true);
 ngOnInit(){this.load();}
 load(){this.loading.set(true); this.api.all().subscribe({next:x=>{this.items.set(x);this.loading.set(false);},error:e=>{this.error.set(errorMessage(e));this.loading.set(false);}});}
 remove(id:number){if(!confirm('Delete this category?'))return; this.error.set('');this.message.set(''); this.api.remove(id).subscribe({next:()=>{this.message.set('Category deleted.');this.load();},error:e=>this.error.set(errorMessage(e))});}
}
