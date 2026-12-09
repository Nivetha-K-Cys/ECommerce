import { Directive, input } from '@angular/core';
@Directive({selector:'[catalogActive]', standalone:true, host:{'[class.catalog-inactive]':'!catalogActive()'}})
export class ActiveDirective { catalogActive=input.required<boolean>(); }
