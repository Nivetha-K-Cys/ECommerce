import { inject } from '@angular/core';
import { HttpInterceptorFn } from '@angular/common/http';
import { API } from '../catalog/services/api';
import { TokenService } from './token.service';
export const authInterceptor:HttpInterceptorFn=(req,next)=>{
 const token=inject(TokenService).token();
 return next(token && req.url.startsWith(API+'/') && ![API+'/auth/login',API+'/auth/register'].includes(req.url)?req.clone({setHeaders:{Authorization:`Bearer ${token}`}}):req);
};
