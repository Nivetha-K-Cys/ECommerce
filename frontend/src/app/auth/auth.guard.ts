import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';
import { Role } from './auth.models';
export const authGuard:CanActivateFn=()=>inject(AuthService).user()?true:inject(Router).createUrlTree(['/login']);
export const roleGuard=(role:Role):CanActivateFn=>()=>{
 const u=inject(AuthService).user(),r=inject(Router);
 return !u?r.createUrlTree(['/login']):u.role===role?true:r.createUrlTree(['/forbidden']);
};
