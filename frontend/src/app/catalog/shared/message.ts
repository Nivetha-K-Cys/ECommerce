import { Component, input } from '@angular/core';
@Component({selector:'catalog-message',standalone:true,styles:['.catalog-error{color:#a11a30}.catalog-success{color:#146c43}'],template:`@if(error()){<p class="catalog-error" role="alert">{{error()}}</p>} @if(message()){<p class="catalog-success" role="status">{{message()}}</p>}`})
export class Message { error=input(''); message=input(''); }
