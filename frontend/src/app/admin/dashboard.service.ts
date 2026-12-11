import { Injectable,inject } from '@angular/core';import { HttpClient } from '@angular/common/http';import { API } from '../catalog/services/api';import { DashboardSummary } from './admin.models';
@Injectable({providedIn:'root'}) export class DashboardService {private http=inject(HttpClient);summary(){return this.http.get<DashboardSummary>(API+'/admin/dashboard/summary');}}
