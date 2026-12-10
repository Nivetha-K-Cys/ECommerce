import { TestBed } from '@angular/core/testing';
import { provideHttpClient,withInterceptors,HttpClient } from '@angular/common/http';
import { provideHttpClientTesting,HttpTestingController } from '@angular/common/http/testing';
import { provideRouter,Router,ActivatedRouteSnapshot,RouterStateSnapshot } from '@angular/router';
import { describe,it,expect,beforeEach,afterEach } from 'vitest';
import { AuthService } from './auth.service';import { TokenService } from './token.service';import { authInterceptor } from './auth.interceptor';import { authGuard,roleGuard } from './auth.guard';import { Login } from './login';import { Register } from './register';import { AuthResponse,Role } from './auth.models';
const api='http://localhost:5050/api';
function sample(role:Role='Customer'):AuthResponse{return {token:'header.'+btoa(JSON.stringify({exp:Math.floor(Date.now()/1000)+300}))+'.signature',user:{userId:1,name:'Demo',email:'demo@example.test',role}};}
describe('Day 3 authentication',()=>{
 beforeEach(()=>{sessionStorage.removeItem('ecommerce.auth');TestBed.configureTestingModule({providers:[provideRouter([]),provideHttpClient(withInterceptors([authInterceptor])),provideHttpClientTesting()]});});
 afterEach(()=>{TestBed.inject(HttpTestingController).verify();sessionStorage.removeItem('ecommerce.auth');});
 it('stores and removes session token',()=>{const t=TestBed.inject(TokenService);const v=sample();t.save(v);expect(t.token()).toBe(v.token);t.clear();expect(t.token()).toBeNull();});
 it('rejects expired token',()=>{const t=TestBed.inject(TokenService);const v=sample();v.token='header.'+btoa(JSON.stringify({exp:1}))+'.sig';t.save(v);expect(t.token()).toBeNull();});
 it('login stores response',()=>{const auth=TestBed.inject(AuthService);auth.login({email:'demo@example.test',password:'password'}).subscribe();const r=TestBed.inject(HttpTestingController).expectOne(api+'/auth/login');expect(r.request.method).toBe('POST');r.flush(sample());expect(auth.user()?.role).toBe('Customer');auth.logout();expect(auth.user()).toBeNull();});
 it('registration posts customer input',()=>{TestBed.inject(AuthService).register({name:'Demo',email:'demo@example.test',password:'LongPassword!123'}).subscribe();const r=TestBed.inject(HttpTestingController).expectOne(api+'/auth/register');expect(r.request.body.role).toBeUndefined();r.flush(sample().user);});
 it('interceptor attaches token only to API',()=>{TestBed.inject(TokenService).save(sample());const h=TestBed.inject(HttpClient),m=TestBed.inject(HttpTestingController);h.get(api+'/auth/me').subscribe();let r=m.expectOne(api+'/auth/me');expect(r.request.headers.get('Authorization')).toContain('Bearer ');r.flush({});h.get('https://example.test').subscribe();r=m.expectOne('https://example.test');expect(r.request.headers.has('Authorization')).toBe(false);r.flush({});});
 it('guards reject anonymous and wrong role',()=>{const route={} as ActivatedRouteSnapshot,state={} as RouterStateSnapshot;const run=(g:typeof authGuard)=>TestBed.runInInjectionContext(()=>g(route,state));expect(TestBed.inject(Router).serializeUrl(run(authGuard) as any)).toBe('/login');TestBed.inject(TokenService).save(sample());expect(run(authGuard)).toBe(true);expect(TestBed.inject(Router).serializeUrl(run(roleGuard('Admin')) as any)).toBe('/forbidden');expect(run(roleGuard('Customer'))).toBe(true);});
 it('login form requires valid email and password',()=>{const f=TestBed.createComponent(Login);expect(f.componentInstance.form.invalid).toBe(true);f.componentInstance.form.setValue({email:'demo@example.test',password:'abc'});expect(f.componentInstance.form.valid).toBe(true);});
 it('registration form rejects short password',()=>{const f=TestBed.createComponent(Register);f.componentInstance.form.setValue({name:'Demo',email:'demo@example.test',password:'short'});expect(f.componentInstance.form.invalid).toBe(true);f.componentInstance.form.controls.password.setValue('LongPassword!123');expect(f.componentInstance.form.valid).toBe(true);});
});
