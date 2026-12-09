import { Component } from '@angular/core';
import { ProductForm } from './product-form';
@Component({standalone:true,imports:[ProductForm],template:`<catalog-product-form [edit]="true"/>`})
export class EditProduct {}
