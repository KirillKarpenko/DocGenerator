import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TemplateDto, TemplateCreateRequest, TemplateUpdateRequest } from '../models/models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class TemplateService {
  private baseUrl = `${environment.apiUrl}/api/Templates`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<TemplateDto[]> {
    return this.http.get<TemplateDto[]>(this.baseUrl);
  }

  getById(id: string): Observable<TemplateDto> {
    return this.http.get<TemplateDto>(`${this.baseUrl}/${id}`);
  }

  create(req: TemplateCreateRequest): Observable<TemplateDto> {
    return this.http.post<TemplateDto>(this.baseUrl, req);
  }

  update(id: string, req: TemplateUpdateRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, req);
  }

  delete(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`);
  }
}
