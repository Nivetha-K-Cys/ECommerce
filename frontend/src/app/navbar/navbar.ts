import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
@Component({selector:'app-navbar', standalone:true, imports:[RouterLink,RouterLinkActive], template:`<nav><a routerLink="/" routerLinkActive="active" [routerLinkActiveOptions]="{exact:true}">Home</a><a routerLink="/about" routerLinkActive="active">About</a></nav>`})
export class Navbar {}
