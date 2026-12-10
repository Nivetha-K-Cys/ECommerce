import { CatalogProduct } from '../catalog/models/product';
export interface SearchQuery {keyword:string;categoryId:number|null;minPrice:number|null;maxPrice:number|null;sort:string;page:number;pageSize:number;}
export interface CatalogPage {items:CatalogProduct[];total:number;page:number;pageSize:number;}
export interface CartLine {productId:number;name:string;price:number;quantity:number;stock:number;available:boolean;subtotal:number;}
export interface Cart {items:CartLine[];itemCount:number;total:number;}
export const EMPTY_CART:Cart={items:[],itemCount:0,total:0};
export const INITIAL_QUERY:SearchQuery={keyword:'',categoryId:null,minPrice:null,maxPrice:null,sort:'nameAsc',page:1,pageSize:6};
