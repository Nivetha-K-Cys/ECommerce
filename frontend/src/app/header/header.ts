import { Component, Input } from '@angular/core';
@Component({selector:'app-header', standalone:true, template:`<header><div><small>ONLINE STORE</small><h1>{{title}}</h1></div><span class="cart">Cart: {{count}}</span></header>`})
export class Header { @Input() title = ''; @Input() count = 0; }
