import { Component } from '@angular/core';
import { CategoryForm } from './category-form';
@Component({standalone:true,imports:[CategoryForm],template:`<catalog-category-form [edit]="true"/>`})
export class EditCategory {}
