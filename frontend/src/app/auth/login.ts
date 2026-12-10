import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';
import { errorMessage } from '../catalog/services/api';
@Component({standalone:true,imports:[ReactiveFormsModule,RouterLink],templateUrl:'./login.html',styleUrl:'./auth.css'})
export class Login {
 private fb=inject(FormBuilder);private auth=inject(AuthService);private router=inject(Router);
 form=this.fb.nonNullable.group({email:['',[Validators.required,Validators.email,Validators.maxLength(254)]],password:['',[Validators.required,Validators.maxLength(128)]]});
 error=signal('');busy=signal(false);
 submit(){if(this.form.invalid||this.busy()){this.form.markAllAsTouched();return;}this.busy.set(true);this.error.set('');this.auth.login(this.form.getRawValue()).subscribe({next:r=>{this.busy.set(false);void this.router.navigateByUrl(r.user.role==='Admin'?'/admin':'/customer');},error:e=>{this.error.set(errorMessage(e));this.busy.set(false);}});}
}
