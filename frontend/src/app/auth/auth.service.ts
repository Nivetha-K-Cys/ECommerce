import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { API } from '../catalog/services/api';
import { AuthResponse, LoginInput, RegisterInput, User } from './auth.models';
import { TokenService } from './token.service';
@Injectable({providedIn:'root'})
export class AuthService {
 private http=inject(HttpClient);private tokens=inject(TokenService);
 register(data:RegisterInput){return this.http.post<User>(API+'/auth/register',data);}
 login(data:LoginInput){return this.http.post<AuthResponse>(API+'/auth/login',data).pipe(tap(r=>this.tokens.save(r)));}
 me(){return this.http.get<User>(API+'/auth/me');}
 logout(){this.tokens.clear();}
 user(){return this.tokens.current()?.user??null;}
}
