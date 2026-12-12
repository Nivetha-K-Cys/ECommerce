import { Injectable,computed,signal,inject } from '@angular/core';
import { HttpInterceptorFn,HttpErrorResponse } from '@angular/common/http';
import { catchError,defer,finalize,throwError } from 'rxjs';
import { API } from '../catalog/services/api';
@Injectable({providedIn:'root'})
export class RequestState {
 private active=signal(0);readonly loading=computed(()=>this.active()>0);readonly error=signal('');
 begin(){this.active.update(n=>n+1);}
 end(){this.active.update(n=>Math.max(0,n-1));}
 dismiss(){this.error.set('');}
}
export const requestStateInterceptor:HttpInterceptorFn=(req,next)=>{
 const state=inject(RequestState);
 if(!req.url.startsWith(API+'/'))return next(req);
 return defer(()=>{state.begin();return next(req).pipe(catchError((e:HttpErrorResponse)=>{if(e.status===0||e.status>=500)state.error.set(e.status===0?'Cannot reach the API. Check your connection.':'The server could not complete your request. Try again.');return throwError(()=>e);}),finalize(()=>state.end()));});
};
