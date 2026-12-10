export type Role = 'Admin' | 'Customer';
export interface User { userId:number; name:string; email:string; role:Role; }
export interface AuthResponse { token:string; user:User; }
export interface LoginInput { email:string; password:string; }
export interface RegisterInput extends LoginInput { name:string; }
