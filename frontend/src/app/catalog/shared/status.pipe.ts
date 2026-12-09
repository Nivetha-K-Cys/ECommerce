import { Pipe, PipeTransform } from '@angular/core';
@Pipe({name:'catalogStatus', standalone:true})
export class StatusPipe implements PipeTransform { transform(value:boolean):string { return value?'Active':'Inactive'; } }
