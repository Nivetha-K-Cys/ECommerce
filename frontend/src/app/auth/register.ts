import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';
import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[ReactiveFormsModule,RouterLink],templateUrl:'./register.html',styleUrl:'./auth.css'})
export class Register {
 private fb=inject(FormBuilder);private auth=inject(AuthService);private router=inject(Router);
 form=this.fb.nonNullable.group({name:['',[Validators.required,Validators.minLength(2),Validators.maxLength(150)]],email:['',[Validators.required,Validators.email,Validators.maxLength(254)]],password:['',[Validators.required,Validators.minLength(12),Validators.maxLength(128)]]});
 busy=signal(false);error=signal('');
 submit(){if(this.form.invalid||this.busy()){this.form.markAllAsTouched();return;}this.busy.set(true);this.error.set('');this.auth.register(this.form.getRawValue()).subscribe({next:()=>{this.busy.set(false);void this.router.navigateByUrl('/login');},error:e=>{this.error.set(errorMessage(e));this.busy.set(false);}});}
}
