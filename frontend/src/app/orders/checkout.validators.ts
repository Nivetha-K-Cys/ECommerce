import { AbstractControl,ValidationErrors } from '@angular/forms';
export function meaningfulAddress(c:AbstractControl):ValidationErrors|null {return String(c.value??'').trim().length>=10?null:{address:true};}
export function postalCode(c:AbstractControl):ValidationErrors|null {return /^[0-9]{6}$/.test(String(c.value??''))?null:{postal:true};}
