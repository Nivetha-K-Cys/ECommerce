import { Injectable, signal } from '@angular/core';
import { AuthResponse } from './auth.models';
@Injectable({providedIn:'root'})
export class TokenService {
 private readonly key='ecommerce.auth';
 private read():AuthResponse|null { try { return JSON.parse(sessionStorage.getItem(this.key) || 'null'); } catch {return null;} }
 private readonly state=signal<AuthResponse|null>(this.read());
 save(value:AuthResponse){sessionStorage.setItem(this.key,JSON.stringify(value));this.state.set(value);}
 clear(){sessionStorage.removeItem(this.key);this.state.set(null);}
 current():AuthResponse|null {const s=this.state(); if(!s?.token || !s.user) return null;
  try {const raw=s.token.split('.')[1].replace(/-/g,'+').replace(/_/g,'/');const claims=JSON.parse(atob(raw));return typeof claims.exp==='number' && claims.exp*1000>Date.now()?s:null;} catch {return null;}}
 token(){return this.current()?.token??null;}
}
