import { Component, inject, input, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { Category } from '../models/category';
import { ProductService } from '../services/product.service';
import { CategoryService } from '../services/category.service';
import { errorMessage } from '../services/api';
import { Message } from '../shared/message';
@Component({selector:'catalog-product-form',standalone:true,imports:[ReactiveFormsModule,RouterLink,Message],templateUrl:'./product-form.html',styleUrl:'../catalog.css'})
export class ProductForm implements OnInit {
 edit=input(false); private api=inject(ProductService);private categories=inject(CategoryService);private router=inject(Router);private route=inject(ActivatedRoute);private fb=inject(FormBuilder).nonNullable; id=0; error=signal(''); busy=signal(false); ready=signal(false); choices=signal<Category[]>([]);
 form=this.fb.group({name:['',[Validators.required,Validators.maxLength(150)]],description:['',Validators.maxLength(500)],price:[0,[Validators.required,Validators.min(0),Validators.max(9999999999999999)]],stock:[0,[Validators.required,Validators.min(0),Validators.max(2147483647),Validators.pattern(/^[0-9]+$/)]],categoryId:[0,[Validators.required,Validators.min(1)]],isActive:[true]});
 ngOnInit(){this.id=Number(this.route.snapshot.paramMap.get('id'));forkJoin({categories:this.categories.all(),product:this.edit()?this.api.get(this.id):of(null)}).subscribe({next:x=>{this.choices.set(x.categories);if(x.product)this.form.patchValue(x.product);this.ready.set(true);},error:e=>this.error.set(errorMessage(e))});}
 save(){if(!this.ready()||this.busy()||this.form.invalid){this.form.markAllAsTouched();return;}const data=this.form.getRawValue();if(!Number.isFinite(data.price)||Math.abs(data.price*100-Math.round(data.price*100))>0.00001){this.error.set('Price must have at most two decimal places.');return;}this.busy.set(true);this.error.set('');(this.edit()?this.api.update(this.id,data):this.api.create(data)).subscribe({next:()=>{this.busy.set(false);void this.router.navigateByUrl('/admin/products');},error:e=>{this.error.set(errorMessage(e));this.busy.set(false);}});}
}
