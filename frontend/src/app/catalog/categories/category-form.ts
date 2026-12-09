import { Component, inject, input, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink, ActivatedRoute } from '@angular/router';
import { CategoryService } from '../services/category.service';
import { errorMessage } from '../services/api';
import { Message } from '../shared/message';
@Component({selector:'catalog-category-form',standalone:true,imports:[ReactiveFormsModule,RouterLink,Message],templateUrl:'./category-form.html',styleUrl:'../catalog.css'})
export class CategoryForm implements OnInit {
 edit=input(false); private api=inject(CategoryService); private router=inject(Router); private route=inject(ActivatedRoute); private fb=inject(FormBuilder).nonNullable; id=0; error=signal(''); busy=signal(false); ready=signal(true);
 form=this.fb.group({name:['',[Validators.required,Validators.maxLength(100)]],description:['',Validators.maxLength(500)],isActive:[true]});
 ngOnInit(){if(this.edit()){this.ready.set(false);this.id=Number(this.route.snapshot.paramMap.get('id'));this.api.get(this.id).subscribe({next:x=>{this.form.patchValue(x);this.ready.set(true);},error:e=>this.error.set(errorMessage(e))});}}
 save(){if(!this.ready()||this.busy()||this.form.invalid){this.form.markAllAsTouched();return;} this.busy.set(true);this.error.set('');const data=this.form.getRawValue();(this.edit()?this.api.update(this.id,data):this.api.create(data)).subscribe({next:()=>{this.busy.set(false);void this.router.navigateByUrl('/admin/categories');},error:e=>{this.error.set(errorMessage(e));this.busy.set(false);}});}
}
